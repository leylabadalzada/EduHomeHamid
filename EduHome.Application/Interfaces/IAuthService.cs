using EduHome.DTOS.Auth;
using EduHome.DTOS.Responses;

namespace EduHome.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse> LoginAsync(LoginDto dto);
        Task<ApiResponse> LogoutAsync(string refreshToken);
        Task<ApiResponse> UpdateAccessToken(string refreshtoken);
        //forgot password - emaile otp gondermekdir
        //reset password - otp dogru oldugu halda sifrenin 0lanmasidir. 
    }
}
