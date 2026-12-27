using MediatR;
using SkillConnect.Application.Common.Results;


namespace SkillConnect.Application.Features.Auth.Commands.Login
{
    public record LoginCommand(string Email, string Password) : IRequest<Result<AuthTokensDto>>
    {
    }
}
