using EduHome.DTOS.AppUser;
using EduHome.DTOS.Responses;
using EduHome.Extentions;
using EduHome.Models;
using EduHome.Models.BaseModels;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<BaseUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _accessor;
        private readonly IEmailService _emailService;
        private readonly IOtpService _otpService;

        public AccountService(UserManager<BaseUser> userManager, IWebHostEnvironment env, IHttpContextAccessor accessor, IEmailService emailService, IOtpService otpService)
        {
            _userManager = userManager;
            _env = env;
            _accessor = accessor;
            _emailService = emailService;
            _otpService = otpService;
        }

        public async Task<ApiResponse> RegisterAsync(AppUserRegisterDto dto)
        {
            if (dto.PasswordConfirm != dto.Password) return new ApiResponse
            {
                StatusCode = 400,
                Message = "Password do not match!"
            };
            var user = new AppUser
            {
                Birthdate = dto.Birthdate,
                Email = dto.Email,
                Firstname = dto.Firstname,
                Lastname = dto.Lastname,
                PhoneNumber = dto.PhoneNumber,
                UserName = dto.Username,
                ProfilePhoto = await dto.ProfilePhoto.CreateFileAsync(_env.WebRootPath, "images", "users"),
            };
            user.ProfilePhotoURL = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/users/{user.ProfilePhoto}";

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded) return new ApiResponse
            {
                StatusCode = Convert.ToInt32(result.Errors.FirstOrDefault().Code),
                Message = result.Errors.FirstOrDefault().Description
            };

            result = await _userManager.AddToRoleAsync(user, "user");
            if (!result.Succeeded) return new ApiResponse
            {
                StatusCode = Convert.ToInt32(result.Errors.FirstOrDefault().Code),
                Message = result.Errors.FirstOrDefault().Description
            };
            var otp = _otpService.GenerateOtp(user.Email);
            await _emailService.SendEmailAsync(user.Email, "Verify Email", $"EduHome-a xoş gəlmisiniz, zəhmət olmasa aşağıdakı kodu müvafiq xanaya daxil edin: {otp} Kod 5 dəqiqə ərində keçərlidir.");

            return new ApiResponse
            {
                StatusCode = 201,
                Message = "Registered successfully!"
            };
        }

        public async Task<ApiResponse> GetAllAsync()
        {
            var users = await _userManager.Users.OfType<AppUser>().ToListAsync();
            var dtos = users.Select(user => new AppUserGetDto
            {
                ProfilePhotoURL = user.ProfilePhotoURL,
                Birthdate = user.Birthdate,
                Email = user.Email,
                Id = user.Id,
                Firstname = user.Firstname,
                Lastname = user.Lastname,
                Username = user.UserName,
                PhoneNumber = user.PhoneNumber,
                EmailConfirmed = user.EmailConfirmed
            }).ToList();
            return new ApiResponse
            {
                StatusCode = 200,
                Data = dtos
            };
        }

        public async Task<ApiResponse> VerifyEmailAsync(string email, int otp)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) new ApiResponse { StatusCode = 404, Message = "User not found" };
            var result = _otpService.VerifyOtp(email, otp);
            if (!result) new ApiResponse { StatusCode = 500, Message = "Invalid Otp" };
            user.EmailConfirmed = true;
            var userResult = await _userManager.UpdateAsync(user);
            return userResult.Succeeded ?
                new ApiResponse
                {
                    StatusCode = 200,
                    Message = "Email confirmed successfully!"
                } :
                new ApiResponse
                {
                    StatusCode = 500,
                    Message = "Confirm failed!"
                };
        }
    }
}
