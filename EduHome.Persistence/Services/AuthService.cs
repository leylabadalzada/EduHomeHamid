using EduHome.Data;
using EduHome.DTOS.Auth;
using EduHome.DTOS.Responses;
using EduHome.Models;
using EduHome.Models.BaseModels;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class AuthService : IAuthService
    {
        readonly SignInManager<BaseUser> _signManager;
        readonly UserManager<BaseUser> _userManager;
        readonly ITokenService _tokenService;
        readonly AppDbContext _context;

        public AuthService(SignInManager<BaseUser> signManager, UserManager<BaseUser> userManager, ITokenService tokenService, AppDbContext context)
        {
            _signManager = signManager;
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
        }

        public async Task<ApiResponse> LoginAsync(LoginDto dto)
        {
            var check = false;
            //username-e uygun db-de user olub olmamasini yoxlayiriq.
            var user = await _userManager.FindByNameAsync(dto.Username);
            if (user == null)
            {
                check = false;
            }
            if (!user.EmailConfirmed) return new ApiResponse { StatusCode = 400, Message = "Please, firstly confirm your email." };

            //userin yazdigi sifrenin dogrulugunu yoxlayiriq
            var result = await _signManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!result.Succeeded) return new ApiResponse { StatusCode = 400, Message = "Username or password is not correct!" };

            var roles = await _userManager.GetRolesAsync(user);
            //jwt token elde edirik (qirmizi qolbaq)
            var token = _tokenService.GenerateJwtToken(user, roles.FirstOrDefault());

            //refresh tokeni elde edirik ve db-e gondermek ucun obyekt yaradiriq,
            var refreshToken = new RefreshToken
            {
                Token = _tokenService.GenerateRefreshToken(),
                ExpiresIn = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow.AddHours(4),
                UserId = user.Id
            };
            //contextle db-e elave edirik. xeta hallarini nezere aliriq.
            var contextResult = await _context.AddAsync(refreshToken);
            if (contextResult.State != EntityState.Added) return new ApiResponse()
            {
                StatusCode = 500,
                Message = "Add failed!"
            };
            var saveCount = await _context.SaveChangesAsync();
            if (saveCount <= 0) return new ApiResponse
            {
                StatusCode = 500,
                Message = "Save failed"
            };

            //geriye tokenleri ve jwt tokenin bitme vaxtini gonderirik.
            return new ApiResponse
            {
                StatusCode = 200,
                Message = "Login Successfully!",
                Data = new TokenDto
                {
                    JwtToken = token,
                    ExpiresIn = DateTime.UtcNow.AddHours(5),
                    RefreshToken = refreshToken.Token
                }
            };
        }

        public async Task<ApiResponse> UpdateAccessToken(string refreshtoken)
        {
            //bize gelen tokene esasen db-de refresh tokeninin movcudlugunu axtaririq
            var rToken = await _context.RefreshTokens.Include(r => r.User).FirstOrDefaultAsync(r => r.Token == refreshtoken && r.ExpiresIn >= DateTime.UtcNow);
            if (rToken == null) return new ApiResponse() { StatusCode = 404, Message = "Refresh token not found or expired!" };
            //refresh tokenin aid oldugu useri tapiriq
            var user = rToken.User;
            var roles = await _userManager.GetRolesAsync(user);
            //userin melumatlarina esasen jwt tokeni yenileyirik.
            var accessToken = _tokenService.GenerateJwtToken(user, roles.FirstOrDefault());
            //refresh tokeni yenileyirik (sadece security)
            rToken.Token = _tokenService.GenerateRefreshToken();
            rToken.ExpiresIn = DateTime.UtcNow.AddDays(7);
            rToken.UpdatedAt = DateTime.UtcNow;

            //refresh tokeni db-de yenileyirik
            var result = _context.Update(rToken);

            if (result.State != EntityState.Modified) return new ApiResponse()
            {
                StatusCode = 500,
                Message = "Update failed!"
            };
            var saveCount = await _context.SaveChangesAsync();
            if (saveCount <= 0) return new ApiResponse
            {
                StatusCode = 500,
                Message = "Save failed"
            };

            return new ApiResponse
            {
                StatusCode = 200,
                Message = "Access token updated successfully!",
                Data = new TokenDto
                {
                    JwtToken = accessToken,
                    ExpiresIn = DateTime.UtcNow.AddHours(5),
                    RefreshToken = rToken.Token
                }
            };

        }

        public async Task<ApiResponse> LogoutAsync(string refreshToken)
        {
            //bize gelen tokene esasen db-de refresh tokeninin movcudlugunu axtaririq
            var rToken = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == refreshToken && r.ExpiresIn >= DateTime.UtcNow);
            if (rToken == null) return new ApiResponse() { StatusCode = 404, Message = "Refresh token not found or expired!" };

            var result = _context.Remove(rToken);
            if (result.State != EntityState.Deleted) return new ApiResponse()
            {
                StatusCode = 500,
                Message = "Delete failed!"
            };
            var saveCount = await _context.SaveChangesAsync();
            if (saveCount <= 0) return new ApiResponse
            {
                StatusCode = 500,
                Message = "Save failed"
            };

            return new ApiResponse
            {
                StatusCode = 204
            };
        }
    }
}
