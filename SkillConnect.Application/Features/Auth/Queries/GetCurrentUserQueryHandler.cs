using MediatR;
using SkillConnect.Application.Common.Results;
using SkillConnect.Application.Interfaces;

namespace SkillConnect.Application.Features.Auth.Queries
{
    public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, Result<IdentityAccount>>
    {
        private readonly IIdentityService _identity;
        private readonly ICurrentUserService _currentUser;

        public GetCurrentUserQueryHandler(IIdentityService identity,ICurrentUserService currentUser)
        {
            _identity = identity;
            _currentUser = currentUser;
        }
        public async Task<Result<IdentityAccount>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId == null)
            {
                return Result<IdentityAccount>.Failure(ErrorType.Unauthorized,"Unauthorized.");
            }

            var account = await _identity.GetByIdAsync(_currentUser.UserId.Value);
            if (account == null)
            {
                return Result<IdentityAccount>.Failure(ErrorType.NotFound,"User not found.");
            }

            return Result<IdentityAccount>.Success( account,"User found.");
        }
    }
}
