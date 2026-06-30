using EduHome.Models;

namespace EduHome.DTOS.CourseFeature
{
    public class CourseFeatureCreateDTO
    {
        public Guid CourseID { get; set; }
        public string Property { get; set; }
        public string Value { get; set; }
    }
}
