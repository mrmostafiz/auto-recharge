namespace AutoRecharge.Application.DTOs;

public record BootstrapStatusResponse(bool RequiresAdminSetup);

public record BootstrapAdminRequest(
    string Username,
    string FullName,
    string Password,
    string? Email,
    string? PhoneNumber);

public record LoginRequest(string Username, string Password);

public record RefreshTokenRequest(string RefreshToken);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    UserProfileDto User);

public record UserProfileDto(
    Guid Id,
    string Username,
    string FullName,
    string? Email,
    string? PhoneNumber,
    IReadOnlyList<string> Roles,
    bool IsActive,
    DateTime? LastLoginUtc);
