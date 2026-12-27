using MediatR;
using SkillConnect.Application.Common.Results;
using SkillConnect.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Auth.Commands.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand,Result<IdentityAccount>>
    {
        private readonly IIdentityService _identity;
        public RegisterCommandHandler(IIdentityService identity)
        {
            _identity = identity;
        }
        public async Task<Result<IdentityAccount>> Handle(RegisterCommand request,CancellationToken cancellationToken)
        {
            return await _identity.RegisterAsync( request.Email,request.Password);
        }
    }
}
