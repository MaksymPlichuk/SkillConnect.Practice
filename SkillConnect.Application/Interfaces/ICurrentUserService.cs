using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Interfaces
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        Guid? SessionId { get; }

        bool IsAuthenticated { get; }
    }
}
