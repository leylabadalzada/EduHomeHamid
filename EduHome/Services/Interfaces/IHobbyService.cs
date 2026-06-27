using EduHome.DTOS.Category;
using EduHome.DTOS.Hobby;

namespace EduHome.Services.Interfaces
{
    public interface IHobbyService
    {
        Task<bool> CreatAsync(HobbyCreatDTO dto);
        Task<bool> RemoveAsync(Guid id);
        Task<List<HobbyGetDTO>> GetAllAsync();

        Task<bool> UpdateAsync(Guid id, HobbyUpdateDTO dto);

        Task<HobbyGetDTO> GetById(Guid id);


        Task<bool> ToggleAsync(Guid id);
    }
}
