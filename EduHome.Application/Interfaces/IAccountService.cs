using EduHome.DTOS.AppUser;
using EduHome.DTOS.Responses;

namespace EduHome.Services.Interfaces
{
    public interface IAccountService
    {
        Task<ApiResponse> GetAllAsync();
        Task<ApiResponse> RegisterAsync(AppUserRegisterDto dto); //todo: Eger istifadeci profil sekli yuklemek istemese, default profile photo-a menimsedin.
        Task<ApiResponse> VerifyEmailAsync(string email, int otp);
        //ChangeProfilePhotoAsync
        //RemoveAccountAsync
        //UpdateAccountAsync (ad, soyad)
        //resendotpasync
        //changepassword

    }
}
