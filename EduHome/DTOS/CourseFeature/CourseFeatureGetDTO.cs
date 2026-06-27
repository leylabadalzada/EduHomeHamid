using EduHome.Models;

namespace EduHome.DTOS.CourseFeature
{
    public class CourseFeatureGetDTO
    {
        public Guid ID { get; set; }
        public Guid CourseID { get; set; }
        public string Property { get; set; }
        public string Value { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }


    }
}
