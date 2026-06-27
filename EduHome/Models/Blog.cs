using EduHome.Models.BaseModels;

namespace EduHome.Models
{
    public class Blog : BaseEntity
    {
        public string Image { get; set; }
        public string ImageURL {  get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public DateTime PostDate { get; set; }
        public Guid  TeacherID { get; set; }
        public Guid  CategoryID { get; set; }
        public Category Category { get; set; }
        public Teacher Teacher { get; set; }
        public List<Tag> Tags { get; set; } = new();

     
    }
}
