using AutoRecharge.Application.DTOs;
using AutoRecharge.Application.Interfaces;
using AutoRecharge.Domain.Entities;

namespace AutoRecharge.Application.Services;

public class AuthService
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IAuditService _auditService;

    public AuthService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IAuditService auditService)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _auditService = auditService;
    }

    public async Task<BootstrapStatusResponse> GetBootstrapStatusAsync(CancellationToken cancellationToken = default)
    {
        var anyUsers = await _users.AnyUsersExistAsync(cancellationToken);
        return new BootstrapStatusResponse(!anyUsers);
    }

    public async Task<AuthResponse> BootstrapFirstAdminAsync(
        BootstrapAdminRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        if (await _users.AnyUsersExistAsync(cancellationToken))
            throw new InvalidOperationException("Initial administrator has already been created.");

        ValidatePasswordStrength(request.Password);
        var username = NormalizeUsername(request.Username);

        var adminRole = await _users.GetRoleByNameAsync("Admin", cancellationToken)
            ?? throw new InvalidOperationException("Admin role is missing in database.");

        var user = new User
        {
            Username = username,
            FullName = request.FullName.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            IsActive = true,
            LastLoginUtc = DateTime.UtcNow
        };
        user.UserRoles.Add(new UserRole { User = user, RoleId = adminRole.Id });

        await _users.AddUserAsync(user, cancellationToken);
        await _users.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(user.Id, user.Username, "BOOTSTRAP_ADMIN", nameof(User), user.Id.ToString(),
            "Initial Master Admin account created.", ipAddress, cancellationToken);

        return await IssueTokenPairAsync(user, new[] { adminRole.Name }, ipAddress, cancellationToken);
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        var username = NormalizeUsername(request.Username);
        var user = await _users.GetByUsernameWithRolesAsync(username, cancellationToken);

        if (user == null)
        {
            await _auditService.LogAsync(null, username, "LOGIN_FAILED", nameof(User), null,
                "Unknown username.", ipAddress, cancellationToken);
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        if (!user.IsActive)
        {
            await _auditService.LogAsync(user.Id, user.Username, "LOGIN_BLOCKED_INACTIVE", nameof(User), user.Id.ToString(),
                "Inactive account attempted login.", ipAddress, cancellationToken);
            throw new UnauthorizedAccessException("Account is deactivated. Contact Master Admin.");
        }

        if (user.LockoutEndUtc.HasValue && user.LockoutEndUtc.Value > DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException($"Account locked until {user.LockoutEndUtc.Value:yyyy-MM-dd HH:mm} UTC.");
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            user.FailedLoginAttempts++;
            if (user.FailedLoginAttempts >= MaxFailedAttempts)
            {
                user.LockoutEndUtc = DateTime.UtcNow.Add(LockoutDuration);
            }
            user.UpdatedAtUtc = DateTime.UtcNow;
            await _users.SaveChangesAsync(cancellationToken);

            await _auditService.LogAsync(user.Id, user.Username, "LOGIN_FAILED", nameof(User), user.Id.ToString(),
                $"Invalid password (attempt {user.FailedLoginAttempts}).", ipAddress, cancellationToken);
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;
        user.LastLoginUtc = DateTime.UtcNow;
        user.UpdatedAtUtc = DateTime.UtcNow;
        await _users.SaveChangesAsync(cancellationToken);

        var roles = user.UserRoles.Select(ur => ur.Role.Name).Distinct().ToList();
        await _auditService.LogAsync(user.Id, user.Username, "LOGIN_SUCCESS", nameof(User), user.Id.ToString(),
            $"Roles: {string.Join(",", roles)}", ipAddress, cancellationToken);

        return await IssueTokenPairAsync(user, roles, ipAddress, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(
        RefreshTokenRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new UnauthorizedAccessException("Refresh token is required.");

        var hash = _jwtTokenService.HashToken(request.RefreshToken);
        var existing = await _users.GetRefreshTokenByHashAsync(hash, cancellationToken);

        if (existing == null || !existing.IsActive || !existing.User.IsActive)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        var (newPlain, newHash, newExpiry) = _jwtTokenService.GenerateRefreshToken();
        existing.RevokedAtUtc = DateTime.UtcNow;
        existing.ReplacedByTokenHash = newHash;

        await _users.AddRefreshTokenAsync(new RefreshToken
        {
            UserId = existing.UserId,
            TokenHash = newHash,
            ExpiresAtUtc = newExpiry,
            CreatedByIp = ipAddress
        }, cancellationToken);
        await _users.SaveChangesAsync(cancellationToken);

        var roles = existing.User.UserRoles.Select(ur => ur.Role.Name).Distinct().ToList();
        var (accessToken, accessExp) = _jwtTokenService.GenerateAccessToken(existing.User, roles);

        return new AuthResponse(
            accessToken,
            newPlain,
            accessExp,
            MapProfile(existing.User, roles));
    }

    public async Task LogoutAsync(Guid userId, string username, string? ipAddress, CancellationToken cancellationToken = default)
    {
        await _users.RevokeAllUserRefreshTokensAsync(userId, cancellationToken);
        await _users.SaveChangesAsync(cancellationToken);
        await _auditService.LogAsync(userId, username, "LOGOUT", nameof(User), userId.ToString(),
            "User logged out and refresh tokens revoked.", ipAddress, cancellationToken);
    }

    public async Task ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdWithRolesAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        if (!_passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
            throw new UnauthorizedAccessException("Current password is incorrect.");

        ValidatePasswordStrength(request.NewPassword);
        user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
        user.UpdatedAtUtc = DateTime.UtcNow;

        await _users.RevokeAllUserRefreshTokensAsync(userId, cancellationToken);
        await _users.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(user.Id, user.Username, "PASSWORD_CHANGED", nameof(User), user.Id.ToString(),
            "User changed their password.", ipAddress, cancellationToken);
    }

    private async Task<AuthResponse> IssueTokenPairAsync(
        User user,
        IReadOnlyList<string> roles,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var (accessToken, accessExp) = _jwtTokenService.GenerateAccessToken(user, roles);
        var (refreshPlain, refreshHash, refreshExp) = _jwtTokenService.GenerateRefreshToken();

        await _users.AddRefreshTokenAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshHash,
            ExpiresAtUtc = refreshExp,
            CreatedByIp = ipAddress
        }, cancellationToken);
        await _users.SaveChangesAsync(cancellationToken);

        return new AuthResponse(accessToken, refreshPlain, accessExp, MapProfile(user, roles));
    }

    public static UserProfileDto MapProfile(User user, IReadOnlyList<string> roles) =>
        new(user.Id, user.Username, user.FullName, user.Email, user.PhoneNumber, roles, user.IsActive, user.LastLoginUtc);

    public static void ValidatePasswordStrength(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            throw new ArgumentException("Password must be at least 8 characters long.");
    }

    private static string NormalizeUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.");
        return username.Trim().ToLowerInvariant();
    }
}
