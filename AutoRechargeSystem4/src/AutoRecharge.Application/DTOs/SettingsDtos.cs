using AutoRecharge.Domain.Enums;

namespace AutoRecharge.Application.DTOs;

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
    ProviderAuthType AuthType,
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
    ProviderAuthType AuthType,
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
