using EduHome.DTOS.Course;
using EduHome.DTOS.Teacher;

namespace EduHome.Services.Interfaces
{
    public interface ITeacherService
    {
        Task<bool> CreatAsync(TeacherCreatDTO dto);

        Task<List<TeacherGetDTO>> GetAllAsync();

        Task<TeacherGetDTO> GetByID(Guid id);

        Task<bool> RemoveAsync(Guid id);

        Task<bool> ToggleAsync(Guid id);

        Task<bool> UpdateAsync(Guid id, TeacherUpdateDTO dto);


    }
}
