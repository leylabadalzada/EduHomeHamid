using EduHome.DTOS.Blog;
using EduHome.DTOS.Course;

namespace EduHome.Services.Interfaces
{
    public interface IBlogService
    {
        Task<bool> CreateAsync(BlogCreatDTO dto);
        Task<List<BlogGetDTO>> GetAllAsync();

        Task<bool> RemoveAsync(Guid id);

        Task<bool> UpdateAsync(Guid id, BlogUpdateDTO dto);

        Task<bool> ToggleAsync(Guid id);

        Task<BlogGetDTO> GetByID(Guid id);
    }
}
