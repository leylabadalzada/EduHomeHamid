namespace EduHome.DTOS.Tags
{
    public class TagGetDTO
    {
        public string? TagName { get; set; }
        public Guid ID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
