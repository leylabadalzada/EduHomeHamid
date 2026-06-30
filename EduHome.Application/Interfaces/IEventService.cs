using EduHome.DTOS.Blog;
using EduHome.DTOS.Event;

namespace EduHome.Services.Interfaces
{
    public interface IEventService
    {
        Task<bool> CreateAsync(EventCreatDTO dto);
        Task<List<EventGetDTO>> GetAllAsync();

        Task<bool> RemoveAsync(Guid id);

        Task<bool> UpdateAsync(Guid id, EventUpdateDTO dto);

        Task<bool> ToggleAsync(Guid id);

        Task<EventGetDTO> GetByID(Guid id);
    }
}
