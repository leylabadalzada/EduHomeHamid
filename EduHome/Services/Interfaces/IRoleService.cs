using EduHome.DTOS.Responses;

namespace EduHome.Services.Interfaces
{
    public interface IRoleService
    {
        Task<ApiResponse> CreateAsync(string name);
        Task<ApiResponse> GetAllAsync();
        Task<ApiResponse> RemoveAsync(string id);
    }
}
