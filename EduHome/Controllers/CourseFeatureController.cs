using EduHome.DTOS.CourseFeature;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EduHome.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseFeatureController : ControllerBase
    {
        private readonly ICourseFeatureService _courseFeatureService;

        public CourseFeatureController(ICourseFeatureService courseFeatureService)
        {
            _courseFeatureService = courseFeatureService;
        }

        [HttpPost]

        public  async Task<IActionResult> CreateAsync(CourseFeatureCreateDTO dto)
        {
            var result = await _courseFeatureService.CreateAsync(dto);

            return result ? StatusCode(201, "created succesful") : BadRequest();
        }

        [HttpDelete]

        public async  Task<IActionResult> Remove(Guid id)
        {
            var result = await _courseFeatureService.RemoveAsync(id);

            return result ? StatusCode(204, "Remove succesful") : BadRequest();
        }

        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            var result = await _courseFeatureService.GetAllAsync();

            return StatusCode(200, result);
        }

        [HttpPatch]
        public async Task<IActionResult> Update(Guid id, CourseFeatureUpdateDTO dto)
        {
            var result = await _courseFeatureService.UpdateAsync(id, dto);

            return result ? StatusCode(200, "Update succesfull") : BadRequest();
        }


        [HttpPatch("toggle/{id}")]
        public async Task<IActionResult> Toggle(Guid id)
        {
            var result = await _courseFeatureService.ToggleAsync(id);

            return result ? StatusCode(200, "Toggle succesfull") : BadRequest();
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _courseFeatureService.GetById(id);
            return StatusCode(200, result);
        }
    }
}
