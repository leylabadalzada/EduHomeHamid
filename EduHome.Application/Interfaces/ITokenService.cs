using EduHome.Models.BaseModels;

namespace EduHome.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateJwtToken(BaseUser user, string role);
        string GenerateRefreshToken();
    }
}
