using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Auth
{
    public record AuthTokensDto(string AccessToken, string RefreshToken);
}