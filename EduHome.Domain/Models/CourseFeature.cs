using EduHome.Models.BaseModels;
namespace EduHome.Models
{
    public class CourseFeature : BaseEntity
    {
        public Guid CourseID { get; set; }
        public Course Course { get; set; }
        public string Property { get; set; }
        public string Value { get; set; }
    }
}
