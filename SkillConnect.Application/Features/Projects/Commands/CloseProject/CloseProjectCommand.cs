using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Projects.Commands.CloseProject
{
    public record CloseProjectCommand(int Id) : IRequest<bool>
    {
    }
}
