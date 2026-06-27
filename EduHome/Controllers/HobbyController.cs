using EduHome.DTOS.Category;
using EduHome.DTOS.Hobby;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduHome.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HobbyController : ControllerBase
    {
        private readonly IHobbyService _service;

        public HobbyController(IHobbyService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(HobbyCreatDTO dto)
        {
            var result = await _service.CreatAsync(dto);

            return result ? StatusCode(201, "created succesful") : BadRequest();
        }

        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            return StatusCode(200, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetById(id);
            return StatusCode(200, result);
        }

        [HttpDelete]

        public async Task<IActionResult> Remove(Guid id)
        {
            var result = await _service.RemoveAsync(id);

            return result ? StatusCode(204, "Remove succesful") : BadRequest();
        }

        [HttpPatch("toggle/{id}")]
        public async Task<IActionResult> Toggle(Guid id)
        {
            var result = await _service.ToggleAsync(id);

            return result ? StatusCode(200, "Toggle succesfull") : BadRequest();
        }

        [HttpPatch]
        public async Task<IActionResult> Update(Guid id, HobbyUpdateDTO dto)
        {
            var result = await _service.UpdateAsync(id, dto);

            return result ? StatusCode(200, "Update succesfull") : BadRequest();
        }
    }
}
