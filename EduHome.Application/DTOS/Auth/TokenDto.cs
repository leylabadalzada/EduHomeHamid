namespace EduHome.DTOS.Auth
{
    public class TokenDto
    {
        public string JwtToken { get; set; }
        public DateTime ExpiresIn { get; set; }
        public string RefreshToken { get; set; }
    }
}
