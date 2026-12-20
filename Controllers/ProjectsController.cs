using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Services;

namespace SkillConnect.Practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _service;

        public ProjectsController(IProjectService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] ProjectFilterDto filter)
        {
            if (filter.Page < 1 || filter.PageSize < 1 || filter.PageSize > 100)
            {
                return BadRequest("Invalid pagination parameters");
            }
            return Ok(_service.GetAll(filter));
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var project = _service.GetByID(id);
            if (project == null)
                return NotFound();
            return Ok(project);
        }

        [HttpGet("statistics")]
        public IActionResult GetStatistics()
        {
            return Ok(_service.GetStatistics());
        }
        [HttpGet("skills")]
        public IActionResult GetSkills()
        {
            return Ok(_service.GetAllSkills());
        }
    }
}
