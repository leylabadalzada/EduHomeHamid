using EduHome.DTOS.Course;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EduHome.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;

        public CoursesController(ICourseService service)
        {
            _service = service;
        }

        [HttpPost]

        public async Task<IActionResult> Create(CourseCreatDTO dto)
        {
            var result = await _service.CreateAsync(dto);

            return result ? StatusCode(201, "created succesful") : BadRequest();

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return StatusCode(200, result);
        }

        [HttpDelete]
        public async Task<IActionResult> Remove(Guid id)
        {
            var result = await _service.RemoveAsync(id);


            return result ? StatusCode(204): BadRequest();
        }

        //todo:get elave elemek

        [HttpPatch]
        public async Task<IActionResult> Update(Guid id,CourseUpdateDTO dto)
        {
            var result = await _service.UpdateAsync(id, dto);

            return result ? StatusCode(200 ,"Update succesfull") : BadRequest();
        }

        [HttpPatch("toggle/{id}")]

        public async Task<IActionResult> Toggle(Guid id)
        {
            var result = await _service.ToggleAsync(id);

            return result ? StatusCode(200, "Toggle succesfull") : BadRequest();
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByID(id);
            return StatusCode(200, result);
        }
    }
}
