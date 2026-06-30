using Microsoft.AspNetCore.Http;

namespace EduHome.DTOS.Teacher
{
    public class TeacherUpdateDTO
    {
        public IFormFile? Image { get; set; }
        public string? Name { get; set; }
        public string? EduLevel { get; set; }
        public string? Desc { get; set; }
        public string? Degree { get; set; }
        public int? Experience { get; set; }
        public string? Faculty { get; set; }
    }
}
