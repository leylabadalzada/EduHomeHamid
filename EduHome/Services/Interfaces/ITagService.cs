using EduHome.DTOS.Category;
using EduHome.DTOS.Tags;

namespace EduHome.Services.Interfaces
{
    public interface ITagService
    {
        Task<bool> CreatAsync(TagsCreateDTO dto);
        Task<bool> RemoveAsync(Guid id);
        Task<List<TagGetDTO>> GetAllAsync();
        Task<TagGetDTO> GetById(Guid id);
        Task<bool> UpdateAsync(Guid id, TagUpdateDTO dto);
        Task<bool> ToggleAsync(Guid id);

    }
}
