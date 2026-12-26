using EduHub.Application.Abstractions;
using EduHub.Domain.Entities;

namespace EduHub.Application.Auth;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public interface ITokenService
{
    int ExpiresInSeconds { get; }
    int RefreshTokenDays { get; }
    string GenerateAccessToken(Account account);
}

public interface IRefreshTokenStore
{
    Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken ct = default);
    Task AddAsync(RefreshToken token, CancellationToken ct = default);
    Task RevokeAllAsync(Guid userId, DateTime utcNow, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
