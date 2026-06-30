namespace EduHome.DTOS.Course
{
    public class CourseGetDTO
    {
        public string Image { get; set; }
        public string ImageURL { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public string Info { get; set; }
        public decimal Price { get; set; }
        public Guid CategoryID { get; set; }
        public Guid ID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
        public ICollection<string> Tags { get; set; } = new List<string>();
    }
}
