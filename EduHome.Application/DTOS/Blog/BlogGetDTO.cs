using Microsoft.AspNetCore.Http;

namespace EduHome.DTOS.Blog
{
    public class BlogGetDTO
    {
        public Guid ID { get; set; }
        public IFormFile Image { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public string ImageURL { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
