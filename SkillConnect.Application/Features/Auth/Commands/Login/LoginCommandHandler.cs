using MediatR;
using SkillConnect.Application.Common.Results;
using SkillConnect.Application.Interfaces;
using SkillConnect.Domain.Entities;


namespace SkillConnect.Application.Features.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthTokensDto>>
    {
        private readonly IIdentityService _identity;
        private readonly ITokenService _tokens;
        private readonly IAppDbContext _db;
        public LoginCommandHandler(IIdentityService identity, ITokenService tokens, IAppDbContext db)
        {
            _identity = identity;
            _tokens = tokens;
            _db = db;
        }
        public async Task<Result<AuthTokensDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var result = await _identity.VerifyCredentialsAsync(request.Email, request.Password);
            if (!result.IsSuccess)
            {
                return Result<AuthTokensDto>.Failure(result.Error ?? ErrorType.Unauthorized, result.Message);
            }

            var account = result.Payload!;
            var refreshToken = _tokens.GenerateRefreshToken();
            var now = DateTime.UtcNow;

            var session = new RefreshSession
            {
                Id = Guid.NewGuid(),
                UserId = account.Id,
                TokenHash = _tokens.HashRefreshToken(refreshToken),

                CreatedAtUtc = now,
                ExpiresAtUtc = now.Add(_tokens.RefreshLifetime)
            };

            _db.RefreshSessions.Add(session);
            await _db.SaveChangesAsync(cancellationToken);

            var accessToken = _tokens.GenerateAccessToken(account, session.Id);
            return Result<AuthTokensDto>.Success(new AuthTokensDto(accessToken, refreshToken),"Login successful.");
        }
    }
}
