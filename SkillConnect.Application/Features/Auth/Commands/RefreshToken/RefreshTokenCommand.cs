using MediatR;
using SkillConnect.Application.Common.Results;

namespace SkillConnect.Application.Features.Auth.Commands.RefreshToken
{
    public record RefreshTokenCommand(string RefreshToken): IRequest<Result<AuthTokensDto>>
    {
    }
}
