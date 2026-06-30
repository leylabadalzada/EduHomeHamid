using Microsoft.AspNetCore.Identity;

namespace EduHome.Models.BaseModels
{
    public class BaseUser : IdentityUser
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public ICollection<RefreshToken> Tokens { get; set; } = new List<RefreshToken>();
    }
}
