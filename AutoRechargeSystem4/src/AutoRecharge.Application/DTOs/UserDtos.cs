namespace AutoRecharge.Application.DTOs;

public record CreateUserRequest(
    string Username,
    string FullName,
    string Password,
    string RoleName,
    string? Email,
    string? PhoneNumber);

public record UpdateUserRequest(
    string FullName,
    string RoleName,
    string? Email,
    string? PhoneNumber,
    bool IsActive);

public record ResetUserPasswordRequest(string NewPassword);

public record UserSummaryDto(
    Guid Id,
    string Username,
    string FullName,
    string? Email,
    string? PhoneNumber,
    string RoleName,
    bool IsActive,
    int FailedLoginAttempts,
    DateTime? LockoutEndUtc,
    DateTime? LastLoginUtc,
    DateTime CreatedAtUtc);

public record AuditLogDto(
    long Id,
    string Username,
    string Action,
    string EntityName,
    string? EntityId,
    string? Details,
    string? IpAddress,
    DateTime CreatedAtUtc);
