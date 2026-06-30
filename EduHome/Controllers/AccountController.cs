using EduHome.DTOS.AppUser;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EduHome.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        readonly IAccountService _service;

        public AccountController(IAccountService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Register(AppUserRegisterDto dto)
        {
            var result = await _service.RegisterAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail(string email, int otp)
        {
            var result = await _service.VerifyEmailAsync(email, otp);
            return StatusCode(result.StatusCode, result);
        }
    }
}
