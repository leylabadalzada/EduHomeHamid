using EduHome.DTOS.Category;
using EduHome.DTOS.Skill;

namespace EduHome.Services.Interfaces
{
    public interface ISkillService
    {
        Task<bool> CreatAsync(SkillCreatDTO dto);
        Task<bool> RemoveAsync(Guid id);
        Task<List<SkillGetDTO>> GetAllAsync();
        Task<bool> UpdateAsync(Guid id, SkillUpdateDTO dto);
        Task<SkillGetDTO> GetById(Guid id);
        Task<bool> ToggleAsync(Guid id);
    }
}
