namespace EduHome.Services.Interfaces
{
    public interface IOtpService
    {
        string GenerateOtp(string email);
        bool VerifyOtp(string email, int otp);
    }
}
