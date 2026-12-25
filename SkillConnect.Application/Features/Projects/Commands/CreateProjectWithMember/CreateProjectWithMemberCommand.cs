using MediatR;
using SkillConnect.Practice.Dtos;

namespace SkillConnect.Application.Features.Projects.Commands.CreateProjectWithMember
{
    public record CreateProjectWithMemberCommand(CreateProjectWithMemberDto Dto) : IRequest<ProjectDto?>
    {
    }
}
