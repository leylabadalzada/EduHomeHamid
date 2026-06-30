using EduHome.DTOS.Blog;
using EduHome.DTOS.Slider;

namespace EduHome.Services.Interfaces
{
    public interface ISliderService
    {
        Task<bool> CreateAsync(SliderCreatDTO dto);
        Task<List<SliderGetDTO>> GetAllAsync();

        Task<bool> RemoveAsync(Guid id);

        Task<bool> UpdateAsync(Guid id, SliderUpdateDTO dto);

        Task<bool> ToggleAsync(Guid id);

        Task<SliderGetDTO> GetByID(Guid id);
    }
}
