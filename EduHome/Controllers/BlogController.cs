using EduHome.DTOS.Blog;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHome.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        private readonly IBlogService _service;

        public BlogController(IBlogService service)
        {
            _service = service;
        }

        [HttpPost]

        public async Task<IActionResult> Create(BlogCreatDTO dto)
        {
            var result = await _service.CreateAsync(dto);

            return result ? StatusCode(201, "created succesful") : BadRequest();

        }

        [HttpGet]
        [Authorize(Roles = "user")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return StatusCode(200, result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByID(id);
            return StatusCode(200, result);
        }

        [HttpDelete]
        public async Task<IActionResult> Remove(Guid id)
        {
            var result = await _service.RemoveAsync(id);

            return result ? StatusCode(204) : BadRequest();
        }

        [HttpPatch("toggle/{id}")]

        public async Task<IActionResult> Toggle(Guid id)
        {
            var result = await _service.ToggleAsync(id);

            return result ? StatusCode(200, "Toggle succesfull") : BadRequest();
        }

        [HttpPatch]
        public async Task<IActionResult> Update(Guid id, BlogUpdateDTO dto)
        {
            var result = await _service.UpdateAsync(id, dto);

            return result ? StatusCode(200, "Update succesfull") : BadRequest();
        }

    }


    //todo:blog sekil gosdermir
}
