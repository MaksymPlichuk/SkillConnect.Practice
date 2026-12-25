using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillConnect.Application.Features.Projects.Commands.CloseProject;
using SkillConnect.Application.Features.Projects.Commands.CreateProjectWithMember;
using SkillConnect.Application.Features.Projects.Commands.UpdateProject;
using SkillConnect.Application.Features.Projects.Queries;
using SkillConnect.Application.Features.Projects.Queries.GetProjectById;
using SkillConnect.Application.Features.Projects.Queries.GetProjectDetails;
using SkillConnect.Application.Features.Projects.Queries.GetProjects;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Services;

namespace SkillConnect.Practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _service;
        private readonly IProjectMemberService _memberService;
        private readonly ISender _sender;

        public ProjectsController(IProjectService service, IProjectMemberService memberService, ISender sender)
        {
            _service = service;
            _memberService = memberService;
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProjectFilterDto filter, CancellationToken cancellationToken)
        {
            if (filter.Page < 1 || filter.PageSize < 1 || filter.PageSize > 100) //у майбутньому змінити через Fluent Validation
            {
                return BadRequest("Invalid pagination parameters");
            }
            return Ok(await _sender.Send(new GetProjectsQuery(filter),cancellationToken));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
        {
            var project = await _sender.Send(new GetProjectByIdQuery(id), cancellationToken);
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
            return Ok(await _sender.Send(new UpdateProjectCommand(dto.Id,dto)));
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteProject(int id)
        {
            return Ok(await _service.DeleteAsync(id));
        }
        //[HttpGet("TestTracking")]
        //public async Task<IActionResult> TestTracking(int id)
        //{
        //    await _service.TestTracking(id);
        //    return Ok();
        //}

        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetailsById(int id, CancellationToken cancellationToken)
        {
            return Ok(await _sender.Send(new GetProjectDetailsQuery(id), cancellationToken));
        }
        //[HttpPost("{id}/details")]
        //public async Task<IActionResult> CreateDevById([FromRoute] int id, [FromBody] ProjectMemberDto)//fix
        //{
        //    return Ok(await _service.CreateAsync(dto));
        //}

        [HttpPost("{projectId}/members")]
        public async Task<IActionResult> AssignProjectMember(int projectId, int developerId, string role)
        {
            return Ok(await _memberService.AddMemberAsync(projectId,developerId,role));
        }
        [HttpDelete("{projectId}/members/{developerId}")]
        public async Task<IActionResult> Remove(int projectId, int developerId)
        {
            return Ok(await _memberService.RemoveMemberAsync(projectId,developerId));
        }

        [HttpPost("with-member")]
        public async Task<IActionResult> CreateProjectWithMember(CreateProjectWithMemberDto dto, CancellationToken cancellationToken)
        {
            var res = await _sender.Send(new CreateProjectWithMemberCommand(dto), cancellationToken);
            if (res == null)
                return BadRequest();
            return Ok(res);
        }
        [HttpPost("close/{id}")]
        public async Task<IActionResult> CloseProject(int id, CancellationToken cancellationToken)
        {
            var res = await _sender.Send(new CloseProjectCommand(id), cancellationToken);
            if (!res)
                return BadRequest();
            return Ok(res);
        }
    }
}
