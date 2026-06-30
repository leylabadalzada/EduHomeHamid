using EduHome.DTOS.AppUser;
using EduHome.DTOS.Responses;

namespace EduHome.Services.Interfaces
{
    public interface IAccountService
    {
        Task<ApiResponse> GetAllAsync();
        Task<ApiResponse> RegisterAsync(AppUserRegisterDto dto);
        Task<ApiResponse> VerifyEmailAsync(string email, int otp);
        //ChangeProfilePhotoAsync
        //RemoveAccount
        //UpdateAccount (ad, soyad)
    }
}
