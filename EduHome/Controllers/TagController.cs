using EduHome.DTOS.Category;
using EduHome.DTOS.Tags;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduHome.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ITagService _service;

        public TagController(ITagService service)
        {
            _service = service;
        }


        [HttpPost]
        public async Task<IActionResult> Create(TagsCreateDTO dto)
        {
            var result = await _service.CreatAsync(dto);

            return result ? StatusCode(201, "created succesful") : BadRequest();
        }

        [HttpDelete]

        public async Task<IActionResult> Remove(Guid id)
        {
            var result = await _service.RemoveAsync(id);

            return result ? StatusCode(204, "Remove succesful") : BadRequest();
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


        [HttpPatch("toggle/{id}")]
        public async Task<IActionResult> Toggle(Guid id)
        {
            var result = await _service.ToggleAsync(id);

            return result ? StatusCode(200, "Toggle succesfull") : BadRequest();
        }

        [HttpPatch]
        public async Task<IActionResult> Update(Guid id, TagUpdateDTO dto)
        {
            var result = await _service.UpdateAsync(id, dto);

            return result ? StatusCode(200, "Update succesfull") : BadRequest();
        }
    }
}
