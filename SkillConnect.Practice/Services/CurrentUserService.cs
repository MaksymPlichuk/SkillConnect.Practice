using SkillConnect.Application.Interfaces;

namespace SkillConnect.API.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _accessor;
        public CurrentUserService(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public int? UserId => IsAuthenticated && int.TryParse(_accessor.HttpContext?.User.FindFirst("sub")?.Value, out var userId) ? userId : null;

        public Guid? SessionId => IsAuthenticated && Guid.TryParse(_accessor.HttpContext?.User.FindFirst("sid")?.Value, out var sessionId) ? sessionId : null;

        public bool IsAuthenticated => _accessor.HttpContext?.User.Identity?.IsAuthenticated == true;
    }
}
