namespace AutoRecharge.Desktop.Models;

public record BootstrapStatusResponse(bool RequiresAdminSetup);
public record BootstrapAdminRequest(string Username, string FullName, string Password, string? Email, string? PhoneNumber);
public record LoginRequest(string Username, string Password);
public record RefreshTokenRequest(string RefreshToken);

public record UserProfileDto(
    Guid Id,
    string Username,
    string FullName,
    string? Email,
    string? PhoneNumber,
    IReadOnlyList<string> Roles,
    bool IsActive,
    DateTime? LastLoginUtc);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    UserProfileDto User);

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

public record ApplicationSettingsDto(
    string BusinessName,
    string CurrencyCode,
    string CurrencySymbol,
    string DefaultLanguage,
    decimal MinRechargeAmount,
    decimal MaxRechargeAmount,
    bool SandboxModeEnabled);

public record UpdateApplicationSettingsRequest(
    string BusinessName,
    string DefaultLanguage,
    decimal MinRechargeAmount,
    decimal MaxRechargeAmount);

public record ProviderConfigurationDto(
    Guid ProviderId,
    string ProviderName,
    string ProviderCode,
    bool IsSandbox,
    string BaseUrl,
    int AuthType,
    bool HasApiKey,
    bool HasApiSecret,
    string RechargeEndpoint,
    string BalanceEndpoint,
    string StatusEndpoint,
    string? CallbackUrl,
    int TimeoutSeconds,
    DateTime UpdatedAtUtc);

public record UpdateProviderConfigurationRequest(
    string ProviderName,
    bool IsSandbox,
    string BaseUrl,
    int AuthType,
    string? ApiKey,
    string? ApiSecret,
    string RechargeEndpoint,
    string BalanceEndpoint,
    string StatusEndpoint,
    string? CallbackUrl,
    int TimeoutSeconds);

public record OperatorDto(
    int Id,
    string Code,
    string Name,
    string BanglaName,
    string DefaultPrefixes,
    decimal MinPrepaidAmount,
    decimal MaxPrepaidAmount,
    decimal MinPostpaidAmount,
    decimal MaxPostpaidAmount,
    bool IsActive);

public record HealthStatusDto(
    string Status,
    bool DatabaseConnected,
    string ProviderMode,
    DateTime ServerTimeUtc);

public record TransactionRowItem(
    int IdNumber,
    string MobileNumber,
    decimal Amount,
    string Status,
    string Time,
    string Type,
    string TransactionId,
    string Mno);
