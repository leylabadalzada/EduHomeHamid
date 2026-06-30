using EduHome.Models.BaseModels;

namespace EduHome.Models
{
    public class AppUser : BaseUser
    {
        public string ProfilePhoto { get; set; }
        public string ProfilePhotoURL { get; set; }
        public DateOnly Birthdate { get; set; }
    }
}
