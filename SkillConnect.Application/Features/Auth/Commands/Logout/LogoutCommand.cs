using MediatR;
using SkillConnect.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Auth.Commands.Logout
{
    public record LogoutCommand : IRequest<Result<Unit>>
    {
    }
}
