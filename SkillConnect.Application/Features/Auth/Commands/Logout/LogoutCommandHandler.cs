using MediatR;
using Microsoft.EntityFrameworkCore;
using SkillConnect.Application.Common.Results;
using SkillConnect.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Auth.Commands.Logout
{
    internal class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result<Unit>>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUserService _currentUser;
        public LogoutCommandHandler(IAppDbContext db, ICurrentUserService currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<Result<Unit>> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId == null || _currentUser.SessionId == null)
            {
                return Result<Unit>.Failure(ErrorType.Unauthorized, "Session not found.");
            }

            var userId = _currentUser.UserId.Value;
            var sessionId = _currentUser.SessionId.Value;
            var now = DateTime.UtcNow;

            await _db.RefreshSessions.Where(x => x.Id == sessionId &&
                       x.UserId == userId &&
                       x.RevokedAtUtc == null)
           .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.RevokedAtUtc, (DateTime?)now), cancellationToken);
            //метод EF Core, який виконує UPDATE без завантаження сутності в пам'ять.

            return Result<Unit>.Success(Unit.Value,"Logout successful.");
        }
    }
}
