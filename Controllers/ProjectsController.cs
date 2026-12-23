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
        public async Task<IActionResult> GetAll([FromQuery] ProjectFilterDto filter)
        {
            if (filter.Page < 1 || filter.PageSize < 1 || filter.PageSize > 100)
            {
                return BadRequest("Invalid pagination parameters");
            }
            return Ok(await _service.GetAllAsync(filter));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var project = await _service.GetByIdAsync(id);
            if (project == null)
                return NotFound();
            return Ok(project);
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            return Ok(await _service.GetStatisticsAsync());
        }
        [HttpGet("skills")]
        public async Task<IActionResult> GetSkills()
        {
            return Ok(await _service.GetAllSkillsAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject([FromForm] CreateProjectDto dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProject([FromForm] UpdateProjectDto dto)
        {
            return Ok(await _service.UpdateAsync(dto.Id, dto));
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteProject(int id)
        {
            return Ok(await _service.DeleteAsync(id));
        }
        [HttpGet("TestTracking")]
        public async Task<IActionResult> TestTracking(int id)
        {
            await _service.TestTracking(id);
            return Ok();
        }

        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetailsById(int id)
        {
            return Ok(await _service.GetProjectDetailsAsync(id));
        }
        //[HttpPost("{id}/details")]
        //public async Task<IActionResult> CreateDevById([FromRoute] int id, [FromBody] ProjectMemberDto)//fix
        //{
        //    return Ok(await _service.CreateAsync(dto));
        //}
        //[HttpDelete("{id}/members/{developerId}")]
        //public async Task<IActionResult> DeleteMemberFromProject()//fix
        //{
        //    return Ok(await _service.CreateAsync(dto));
        //}
    }
}
