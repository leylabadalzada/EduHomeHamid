using Microsoft.AspNetCore.Http;

namespace EduHome.DTOS.Slider
{
    public class SliderUpdateDTO
    {
        public IFormFile? Image { get; set; }
        public string? Title { get; set; }
        public string? Desc { get; set; }
    }
}
