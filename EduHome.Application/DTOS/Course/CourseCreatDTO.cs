using Microsoft.AspNetCore.Http;

namespace EduHome.DTOS.Course
{
    public class CourseCreatDTO
    {
        public IFormFile Image { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public string Info { get; set; }
        public decimal Price { get; set; }
        public Guid CategoryID { get; set; }
        public List<string> Tags { get; set; } = new();
    }
}
