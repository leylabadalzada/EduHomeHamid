namespace EduHome.DTOS.AppUser
{
    public class AppUserGetDto
    {
        public string Id { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string ProfilePhotoURL { get; set; }
        public DateOnly Birthdate { get; set; }
        public string Email { get; set; }

        public string Username { get; set; }
        public string PhoneNumber { get; set; }
        public bool EmailConfirmed { get; set; }

    }
}
