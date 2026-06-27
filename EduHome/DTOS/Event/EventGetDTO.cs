namespace EduHome.DTOS.Event
{
    public class EventGetDTO
    {

        public Guid ID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
        public string Image { get; set; }
        public string ImageUrl { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Location { get; set; }
    }
}
