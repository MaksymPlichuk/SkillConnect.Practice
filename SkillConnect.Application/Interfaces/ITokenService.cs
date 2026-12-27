using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Interfaces
{
    public interface ITokenService
    {
        TimeSpan RefreshLifetime { get; }

        string GenerateAccessToken(IdentityAccount account,Guid sessionId);
        string GenerateRefreshToken();
        string HashRefreshToken(string refreshToken);
    }
}
