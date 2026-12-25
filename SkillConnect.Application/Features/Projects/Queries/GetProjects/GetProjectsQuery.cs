using SkillConnect.Practice.Dtos;
using MediatR;

namespace SkillConnect.Application.Features.Projects.Queries.GetProjects
{
    public record GetProjectsQuery(ProjectFilterDto Filter) : IRequest<PagedResult<ProjectDto>>
    {
    }
}
