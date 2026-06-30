using EduHome.DTOS.CourseFeature;

namespace EduHome.Services.Interfaces
{
    public interface ICourseFeatureService
    {
        Task<bool> CreateAsync(CourseFeatureCreateDTO dto);

        Task<bool> RemoveAsync(Guid id);

        Task<List<CourseFeatureGetDTO>> GetAllAsync();

        Task<bool> UpdateAsync(Guid id, CourseFeatureUpdateDTO dto);

        Task<bool> ToggleAsync(Guid id);

        Task<CourseFeatureGetDTO> GetById(Guid id);
    }
}
