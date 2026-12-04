using AutoRecharge.Application.Interfaces;
using AutoRecharge.Domain.Entities;
using AutoRecharge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AutoRecharge.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AutoRechargeDbContext _db;

    public UserRepository(AutoRechargeDbContext db) => _db = db;

    public Task<bool> AnyUsersExistAsync(CancellationToken cancellationToken = default) =>
        _db.Users.AnyAsync(cancellationToken);

    public Task<User?> GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByUsernameWithRolesAsync(string username, CancellationToken cancellationToken = default) =>
        _db.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public async Task<IReadOnlyList<User>> GetAllWithRolesAsync(string? search, CancellationToken cancellationToken = default)
    {
        var query = _db.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u =>
                u.Username.ToLower().Contains(term) ||
                u.FullName.ToLower().Contains(term) ||
                (u.PhoneNumber != null && u.PhoneNumber.Contains(term)));
        }

        return await query.OrderBy(u => u.Username).ToListAsync(cancellationToken);
    }

    public Task<Role?> GetRoleByNameAsync(string roleName, CancellationToken cancellationToken = default) =>
        _db.Roles.FirstOrDefaultAsync(r => r.Name.ToLower() == roleName.ToLower(), cancellationToken);

    public Task AddUserAsync(User user, CancellationToken cancellationToken = default) =>
        _db.Users.AddAsync(user, cancellationToken).AsTask();

    public Task AddRefreshTokenAsync(RefreshToken token, CancellationToken cancellationToken = default) =>
        _db.RefreshTokens.AddAsync(token, cancellationToken).AsTask();

    public Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        _db.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

    public async Task RevokeAllUserRefreshTokensAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var activeTokens = await _db.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
            token.RevokedAtUtc = DateTime.UtcNow;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}

public class SettingsRepository : ISettingsRepository
{
    private readonly AutoRechargeDbContext _db;

    public SettingsRepository(AutoRechargeDbContext db) => _db = db;

    public async Task<IReadOnlyList<ApplicationSetting>> GetAllSettingsAsync(CancellationToken cancellationToken = default) =>
        await _db.ApplicationSettings.OrderBy(s => s.Key).ToListAsync(cancellationToken);

    public async Task UpsertSettingAsync(string key, string value, string category, CancellationToken cancellationToken = default)
    {
        var existing = await _db.ApplicationSettings.FirstOrDefaultAsync(s => s.Key == key, cancellationToken);
        if (existing == null)
        {
            await _db.ApplicationSettings.AddAsync(new ApplicationSetting
            {
                Key = key,
                Value = value,
                Category = category,
                UpdatedAtUtc = DateTime.UtcNow
            }, cancellationToken);
        }
        else
        {
            existing.Value = value;
            existing.UpdatedAtUtc = DateTime.UtcNow;
        }
    }

    public async Task<IReadOnlyList<Operator>> GetOperatorsAsync(CancellationToken cancellationToken = default) =>
        await _db.Operators.OrderBy(o => o.Id).ToListAsync(cancellationToken);

    public Task<ProviderConfiguration?> GetDefaultProviderConfigurationAsync(CancellationToken cancellationToken = default) =>
        _db.ProviderConfigurations
            .Include(p => p.Provider)
            .FirstOrDefaultAsync(p => p.IsDefault, cancellationToken);

    public async Task<IReadOnlyList<AuditLog>> GetRecentAuditLogsAsync(int take, CancellationToken cancellationToken = default) =>
        await _db.AuditLogs
            .OrderByDescending(a => a.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<bool> CanConnectDatabaseAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _db.Database.CanConnectAsync(cancellationToken);
        }
        catch
        {
            return false;
        }
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}

public class AuditService : IAuditService
{
    private readonly AutoRechargeDbContext _db;

    public AuditService(AutoRechargeDbContext db) => _db = db;

    public async Task LogAsync(
        Guid? userId,
        string username,
        string action,
        string entityName,
        string? entityId,
        string? details,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        await _db.AuditLogs.AddAsync(new AuditLog
        {
            UserId = userId,
            Username = username,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details,
            IpAddress = ipAddress,
            CreatedAtUtc = DateTime.UtcNow
        }, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
