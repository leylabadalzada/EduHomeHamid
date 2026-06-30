using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EduHome.DTOS.AppUser
{
    public class AppUserRegisterDto
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public IFormFile ProfilePhoto { get; set; }
        public DateOnly Birthdate { get; set; }
        [EmailAddress]
        public string Email { get; set; }

        public string Username { get; set; }
        [RegularExpression(@"^(?:(?:\+994|0))(10|50|51|55|60|70|77|99)\d{7}$")]
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        [Compare(nameof(Password))]
        public string PasswordConfirm { get; set; }
    }
}
