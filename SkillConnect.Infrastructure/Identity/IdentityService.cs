using Microsoft.AspNetCore.Identity;
using SkillConnect.Application.Common.Results;
using SkillConnect.Application.Interfaces;

namespace SkillConnect.Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public IdentityService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<Result<IdentityAccount>> RegisterAsync(string email, string password)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                return Result<IdentityAccount>.Failure(ErrorType.Conflict, "Email already in use");
            }
            var user = new AppUser
            {
                Email = email,
                UserName = email
            };
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var message = string.Join("; ", result.Errors.Select(x => x.Description));
                return Result<IdentityAccount>.Failure(ErrorType.Validation, message);
            }
            return Result<IdentityAccount>.Success(await MapAccountAsync(user), "Registraion Succesful");
        }

        public async Task<Result<IdentityAccount>> VerifyCredentialsAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return InvalidCredentials();
            }
            var result = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                return InvalidCredentials();
            }

            return Result<IdentityAccount>.Success(await MapAccountAsync(user),"Login successful.");

        }
        public async Task<IdentityAccount> GetByIdAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return null;

            return await MapAccountAsync(user);
        }

        private async Task<IdentityAccount> MapAccountAsync(AppUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            return new IdentityAccount(user.Id,user.Email ?? "",roles);
        }
        private static Result<IdentityAccount> InvalidCredentials()
        {
            return Result<IdentityAccount>.Failure(ErrorType.Unauthorized, "Invalid email or password.");
        }
    }
}
