using SkillConnect.Application.Common.Results;

namespace SkillConnect.Application.Interfaces
{
    public record IdentityAccount(int Id, string Email, IList<string> Roles);
    public interface IIdentityService
    {
        Task<Result<IdentityAccount>> RegisterAsync(string email, string password);
        Task<Result<IdentityAccount>> VerifyCredentialsAsync(string email, string password);
        Task<IdentityAccount> GetByIdAsync(int id);

    }
}
