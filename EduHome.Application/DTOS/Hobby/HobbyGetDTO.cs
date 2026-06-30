namespace EduHome.DTOS.Hobby
{
    public class HobbyGetDTO
    {
        public Guid ID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
        public string HobbyName { get; set; }
    }
}
