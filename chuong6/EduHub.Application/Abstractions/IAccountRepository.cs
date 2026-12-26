namespace EduHub.Application.Abstractions;

public record UserClaim(string Type, string Value);

public record Account(
    Guid Id,
    string Email,
    string DisplayName,
    string PasswordHash,
    IReadOnlyList<string> Roles,
    IReadOnlyList<UserClaim> Claims);

public record RegisterResult(Account? Account, IReadOnlyList<string> Errors)
{
    public bool Succeeded => Account is not null;
}

public interface IAccountRepository
{
    Task<Account?> FindByEmailAsync(string email, CancellationToken ct = default);
    Task<Account?> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task<RegisterResult> CreateMemberAsync(string email, string displayName, string password, CancellationToken ct = default);
}
