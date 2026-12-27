using MediatR;
using SkillConnect.Application.Common.Results;
using SkillConnect.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Auth.Queries
{
    public record GetCurrentUserQuery : IRequest<Result<IdentityAccount>>
    {
    }
}
