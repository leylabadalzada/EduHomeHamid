using Microsoft.AspNetCore.Http;

namespace EduHome.DTOS.Teacher
{
    public class TeacherGetDTO
    {
        public IFormFile Image { get; set; }
        public string Name { get; set; }
        public string EduLevel { get; set; }
        public string Desc { get; set; }
        public string Degree { get; set; }
        public int Experience { get; set; }
        public string Faculty { get; set; }
        public string ImageURL { get; set; }
        public Guid ID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
