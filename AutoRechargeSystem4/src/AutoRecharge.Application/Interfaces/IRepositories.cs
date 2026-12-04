using AutoRecharge.Domain.Entities;

namespace AutoRecharge.Application.Interfaces;

public interface IUserRepository
{
    Task<bool> AnyUsersExistAsync(CancellationToken cancellationToken = default);
    Task<User?> GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByUsernameWithRolesAsync(string username, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> GetAllWithRolesAsync(string? search, CancellationToken cancellationToken = default);
    Task<Role?> GetRoleByNameAsync(string roleName, CancellationToken cancellationToken = default);
    Task AddUserAsync(User user, CancellationToken cancellationToken = default);
    Task AddRefreshTokenAsync(RefreshToken token, CancellationToken cancellationToken = default);
    Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task RevokeAllUserRefreshTokensAsync(Guid userId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ISettingsRepository
{
    Task<IReadOnlyList<ApplicationSetting>> GetAllSettingsAsync(CancellationToken cancellationToken = default);
    Task UpsertSettingAsync(string key, string value, string category, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Operator>> GetOperatorsAsync(CancellationToken cancellationToken = default);
    Task<ProviderConfiguration?> GetDefaultProviderConfigurationAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLog>> GetRecentAuditLogsAsync(int take, CancellationToken cancellationToken = default);
    Task<bool> CanConnectDatabaseAsync(CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
