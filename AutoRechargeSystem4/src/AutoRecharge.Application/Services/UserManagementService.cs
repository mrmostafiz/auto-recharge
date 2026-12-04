using AutoRecharge.Application.DTOs;
using AutoRecharge.Application.Interfaces;
using AutoRecharge.Domain.Entities;

namespace AutoRecharge.Application.Services;

public class UserManagementService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuditService _auditService;

    public UserManagementService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IAuditService auditService)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _auditService = auditService;
    }

    public async Task<IReadOnlyList<UserSummaryDto>> GetUsersAsync(string? search, CancellationToken cancellationToken = default)
    {
        var list = await _users.GetAllWithRolesAsync(search, cancellationToken);
        return list.Select(u => new UserSummaryDto(
            u.Id,
            u.Username,
            u.FullName,
            u.Email,
            u.PhoneNumber,
            u.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? "Employee",
            u.IsActive,
            u.FailedLoginAttempts,
            u.LockoutEndUtc,
            u.LastLoginUtc,
            u.CreatedAtUtc)).ToList();
    }

    public async Task<UserSummaryDto> CreateUserAsync(
        CreateUserRequest request,
        Guid actorUserId,
        string actorUsername,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        AuthService.ValidatePasswordStrength(request.Password);
        var normalizedUsername = request.Username.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedUsername))
            throw new ArgumentException("Username is required.");

        if (await _users.GetByUsernameWithRolesAsync(normalizedUsername, cancellationToken) != null)
            throw new InvalidOperationException($"Username '{normalizedUsername}' already exists.");

        var role = await _users.GetRoleByNameAsync(request.RoleName.Trim(), cancellationToken)
            ?? throw new ArgumentException($"Invalid role '{request.RoleName}'. Allowed: Admin, Manager, Employee.");

        var user = new User
        {
            Username = normalizedUsername,
            FullName = request.FullName.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            IsActive = true
        };
        user.UserRoles.Add(new UserRole { User = user, RoleId = role.Id, Role = role });

        await _users.AddUserAsync(user, cancellationToken);
        await _users.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(actorUserId, actorUsername, "CREATE_USER", nameof(User), user.Id.ToString(),
            $"Created user '{user.Username}' with role '{role.Name}'.", ipAddress, cancellationToken);

        return new UserSummaryDto(
            user.Id, user.Username, user.FullName, user.Email, user.PhoneNumber,
            role.Name, user.IsActive, user.FailedLoginAttempts, user.LockoutEndUtc,
            user.LastLoginUtc, user.CreatedAtUtc);
    }

    public async Task<UserSummaryDto> UpdateUserAsync(
        Guid targetUserId,
        UpdateUserRequest request,
        Guid actorUserId,
        string actorUsername,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdWithRolesAsync(targetUserId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        if (targetUserId == actorUserId && !request.IsActive)
            throw new InvalidOperationException("You cannot deactivate your own active Admin account.");

        var role = await _users.GetRoleByNameAsync(request.RoleName.Trim(), cancellationToken)
            ?? throw new ArgumentException($"Invalid role '{request.RoleName}'.");

        user.FullName = request.FullName.Trim();
        user.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
        user.IsActive = request.IsActive;
        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;
        user.UpdatedAtUtc = DateTime.UtcNow;

        user.UserRoles.Clear();
        user.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id, Role = role });

        if (!user.IsActive)
        {
            await _users.RevokeAllUserRefreshTokensAsync(user.Id, cancellationToken);
        }

        await _users.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(actorUserId, actorUsername, "UPDATE_USER", nameof(User), user.Id.ToString(),
            $"Updated user '{user.Username}', Role='{role.Name}', IsActive={user.IsActive}.", ipAddress, cancellationToken);

        return new UserSummaryDto(
            user.Id, user.Username, user.FullName, user.Email, user.PhoneNumber,
            role.Name, user.IsActive, user.FailedLoginAttempts, user.LockoutEndUtc,
            user.LastLoginUtc, user.CreatedAtUtc);
    }

    public async Task ResetPasswordAsync(
        Guid targetUserId,
        ResetUserPasswordRequest request,
        Guid actorUserId,
        string actorUsername,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        AuthService.ValidatePasswordStrength(request.NewPassword);
        var user = await _users.GetByIdWithRolesAsync(targetUserId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;
        user.UpdatedAtUtc = DateTime.UtcNow;

        await _users.RevokeAllUserRefreshTokensAsync(user.Id, cancellationToken);
        await _users.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(actorUserId, actorUsername, "RESET_USER_PASSWORD", nameof(User), user.Id.ToString(),
            $"Admin reset password for '{user.Username}'.", ipAddress, cancellationToken);
    }
}
