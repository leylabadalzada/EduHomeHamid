using EduHome.Models.BaseModels;
namespace EduHome.Models
{
    public class Event : BaseEntity
    {
        public string Image { get; set; }
        public string ImageUrl { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Location { get; set; }
        public List<Teacher> Teachers { get; set; } = new();
    }
}
