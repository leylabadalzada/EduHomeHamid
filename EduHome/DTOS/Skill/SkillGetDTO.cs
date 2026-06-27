namespace EduHome.DTOS.Skill
{
    public class SkillGetDTO
    {
        public Guid ID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
        public string? SkillName { get; set; }
    }
}
