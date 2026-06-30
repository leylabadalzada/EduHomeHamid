using EduHome.Models.BaseModels;
namespace EduHome.Models
{
    public class Hobby : BaseEntity
    {
        public string HobbyName { get; set; }
        public List<Teacher> Teachers { get; set; } = new();
    }
}
