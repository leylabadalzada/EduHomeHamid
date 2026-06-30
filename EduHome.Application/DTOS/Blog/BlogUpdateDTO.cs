using Microsoft.AspNetCore.Http;

namespace EduHome.DTOS.Blog
{
    public class BlogUpdateDTO
    {
        public IFormFile? Image { get; set; }
        public string? Title { get; set; }
        public string? Desc { get; set; }
    }
}
