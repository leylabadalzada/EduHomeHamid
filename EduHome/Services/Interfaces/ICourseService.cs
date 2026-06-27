using EduHome.Data;
using EduHome.DTOS.Course;

namespace EduHome.Services.Interfaces
{
    public interface ICourseService
    {
        Task<bool> CreateAsync(CourseCreatDTO dto);
        Task<List<CourseGetDTO>> GetAllAsync();

        Task<bool> RemoveAsync(Guid id);

        Task<bool> UpdateAsync(Guid id,CourseUpdateDTO dto);

        Task<bool> ToggleAsync(Guid id);

        Task<CourseGetDTO> GetByID(Guid id);

    }
}
