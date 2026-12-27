using Microsoft.IdentityModel.Tokens;
using SkillConnect.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SkillConnect.Infrastructure.Identity
{
    public class JwtTokenService : ITokenService
    {
        private readonly JwtOptions _options;
        public JwtTokenService(JwtOptions options)
        {
            _options = options;
        }
        public TimeSpan RefreshLifetime => TimeSpan.FromDays(_options.RefreshTokenDays);

        public string GenerateAccessToken(IdentityAccount account, Guid sessionId)
        {
            var claims = new List<Claim>
        {
            new Claim("sub", account.Id.ToString()),    //User

            new Claim("sid", sessionId.ToString()), //User Session

            new Claim("jti", Guid.NewGuid().ToString()) //Access Token
        };
            foreach (var role in account.Roles)
            {
                claims.Add(new Claim("role", role));
            }
            var key = new SymmetricSecurityKey(Convert.FromBase64String(_options.Key));

            var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            
            var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes( _options.AccessTokenMinutes), signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        }

        public string HashRefreshToken(string refreshToken)
        {
            var bytes = Encoding.UTF8.GetBytes(refreshToken);

            return Convert.ToHexString(SHA256.HashData(bytes));
        }
    }
}
