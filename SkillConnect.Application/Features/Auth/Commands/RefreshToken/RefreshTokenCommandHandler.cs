
using MediatR;
using Microsoft.EntityFrameworkCore;
using SkillConnect.Application.Common.Results;
using SkillConnect.Application.Interfaces;

namespace SkillConnect.Application.Features.Auth.Commands.RefreshToken
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthTokensDto>>
    {
        private readonly IAppDbContext _db;
        private readonly IIdentityService _identity;
        private readonly ITokenService _tokens;

        public RefreshTokenCommandHandler(IAppDbContext db,IIdentityService identity,ITokenService tokens)
        {
            _db = db;
            _identity = identity;
            _tokens = tokens;
        }

        public async Task<Result<AuthTokensDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var hash = _tokens.HashRefreshToken(request.RefreshToken);
            var session = await _db.RefreshSessions.SingleOrDefaultAsync( x => x.TokenHash == hash,cancellationToken);

            if (session == null || session.RevokedAtUtc != null || session.ExpiresAtUtc <= DateTime.UtcNow)
            {
                return InvalidToken();
            }

            var account = await _identity.GetByIdAsync(session.UserId);
            if (account == null)
            {
                return InvalidToken();
            }

            var newRefreshToken =  _tokens.GenerateRefreshToken();

            session.TokenHash = _tokens.HashRefreshToken(newRefreshToken);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return InvalidToken();
            }

            var newAccessToken = _tokens.GenerateAccessToken(account, session.Id);

            return Result<AuthTokensDto>.Success(new AuthTokensDto(newAccessToken,newRefreshToken), "Session refreshed.");
        }
        private static Result<AuthTokensDto> InvalidToken()
        {
            return Result<AuthTokensDto>.Failure(ErrorType.Unauthorized,"Invalid or expired refresh token.");
        }
    }
}
