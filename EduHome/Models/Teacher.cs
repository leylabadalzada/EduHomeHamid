using EduHome.Models.BaseModels;
namespace EduHome.Models
{
    public class Teacher : BaseEntity
    {
        public string Image { get; set; }
        public string Name { get; set; }
        public string EduLevel { get; set; }
        public string Desc { get; set; }
        public string Degree { get; set; }
        public int Experience { get; set; }
        public string Faculty { get; set; }
        public string ImageURL {get;set;}
        public List<Event> Events { get; set; } = new();
        public List<Hobby> Hobbies { get; set; } = new();
        public List<Skill> Skills { get; set; } = new();
        public List<Blog> Blogs { get; set; } = new();



    }
}
