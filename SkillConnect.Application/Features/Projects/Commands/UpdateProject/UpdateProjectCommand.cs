using MediatR;
using SkillConnect.Practice.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Projects.Commands.UpdateProject
{
    public record class UpdateProjectCommand(int Id, UpdateProjectDto Dto) : IRequest<bool>
    {
    }
}
