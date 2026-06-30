using EduHome.DTOS.Auth;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EduHome.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _service.LoginAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("update-access-token")]
        public async Task<IActionResult> UpdateAccessToken(string refreshtoken)
        {
            var result = await _service.UpdateAccessToken(refreshtoken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(string refreshToken)
        {
            var result = await _service.LogoutAsync(refreshToken);
            return StatusCode(result.StatusCode);
        }

    }
}
