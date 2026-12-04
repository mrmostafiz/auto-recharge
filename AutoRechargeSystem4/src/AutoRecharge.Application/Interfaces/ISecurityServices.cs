using AutoRecharge.Domain.Entities;

namespace AutoRecharge.Application.Interfaces;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string storedHash);
}

public interface ISecretProtector
{
    string Protect(string plainText);
    string Unprotect(string cipherText);
}

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(User user, IReadOnlyList<string> roles);
    (string PlainToken, string TokenHash, DateTime ExpiresAtUtc) GenerateRefreshToken();
    string HashToken(string plainToken);
}

public interface IAuditService
{
    Task LogAsync(
        Guid? userId,
        string username,
        string action,
        string entityName,
        string? entityId,
        string? details,
        string? ipAddress,
        CancellationToken cancellationToken = default);
}
