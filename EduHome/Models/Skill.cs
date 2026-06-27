using EduHome.Models.BaseModels;
namespace EduHome.Models
{
    public class Skill : BaseEntity
    {
        public string SkillName { get; set; }
        public Guid TeacherID { get; set; }
        public Teacher Teacher  { get; set; }

    }
}
