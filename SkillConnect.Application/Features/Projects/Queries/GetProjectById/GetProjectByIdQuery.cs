
using MediatR;
using SkillConnect.Practice.Dtos;

namespace SkillConnect.Application.Features.Projects.Queries.GetProjectById
{
    public record class GetProjectByIdQuery(int Id) : IRequest<ProjectDto?>
    {
    }
}
