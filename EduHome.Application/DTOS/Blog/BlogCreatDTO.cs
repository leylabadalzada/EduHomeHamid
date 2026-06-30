using Microsoft.AspNetCore.Http;

namespace EduHome.DTOS.Blog
{
    public class BlogCreatDTO
    {
        public IFormFile Image { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public Guid CategoryID { get; set; }
        public Guid TeacherID { get; set; }


    }
}
