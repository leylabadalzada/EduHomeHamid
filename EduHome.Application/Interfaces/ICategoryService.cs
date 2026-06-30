using EduHome.DTOS.Category;
using EduHome.DTOS.Responses;
using EduHome.Enums;

namespace EduHome.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<ApiResponse> CreatAsync(CategoryCreateDTO dto);
        Task<ApiResponse> RemoveAsync(Guid id);
        Task<ApiResponse> GetAllAsync(ViewType type);

        Task<ApiResponse> UpdateAsync(Guid id, CategoryUpdateDTO dto);

        Task<ApiResponse> GetById(Guid id);


        Task<ApiResponse> ToggleAsync(Guid id);


    }
}
