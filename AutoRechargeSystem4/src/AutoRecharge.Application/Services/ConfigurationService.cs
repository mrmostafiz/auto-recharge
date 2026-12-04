using AutoRecharge.Application.DTOs;
using AutoRecharge.Application.Interfaces;
using AutoRecharge.Domain.Entities;

namespace AutoRecharge.Application.Services;

public class ConfigurationService
{
    private readonly ISettingsRepository _settings;
    private readonly ISecretProtector _secretProtector;
    private readonly IAuditService _auditService;

    public ConfigurationService(
        ISettingsRepository settings,
        ISecretProtector secretProtector,
        IAuditService auditService)
    {
        _settings = settings;
        _secretProtector = secretProtector;
        _auditService = auditService;
    }

    public async Task<ApplicationSettingsDto> GetApplicationSettingsAsync(CancellationToken cancellationToken = default)
    {
        var items = (await _settings.GetAllSettingsAsync(cancellationToken))
            .ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase);

        return new ApplicationSettingsDto(
            BusinessName: items.GetValueOrDefault("BusinessName", "Auto Recharge System 4.0"),
            CurrencyCode: items.GetValueOrDefault("CurrencyCode", "BDT"),
            CurrencySymbol: items.GetValueOrDefault("CurrencySymbol", "৳"),
            DefaultLanguage: items.GetValueOrDefault("DefaultLanguage", "en"),
            MinRechargeAmount: decimal.TryParse(items.GetValueOrDefault("MinRechargeAmount"), out var min) ? min : 10m,
            MaxRechargeAmount: decimal.TryParse(items.GetValueOrDefault("MaxRechargeAmount"), out var max) ? max : 50000m,
            SandboxModeEnabled: !bool.TryParse(items.GetValueOrDefault("SandboxModeEnabled"), out var sbx) || sbx);
    }

    public async Task<ApplicationSettingsDto> UpdateApplicationSettingsAsync(
        UpdateApplicationSettingsRequest request,
        Guid actorUserId,
        string actorUsername,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        if (request.MinRechargeAmount <= 0 || request.MaxRechargeAmount < request.MinRechargeAmount)
            throw new ArgumentException("Invalid recharge amount limits.");

        var lang = request.DefaultLanguage == "bn" ? "bn" : "en";

        await _settings.UpsertSettingAsync("BusinessName", request.BusinessName.Trim(), "General", cancellationToken);
        await _settings.UpsertSettingAsync("DefaultLanguage", lang, "General", cancellationToken);
        await _settings.UpsertSettingAsync("MinRechargeAmount", request.MinRechargeAmount.ToString("0.##"), "Recharge", cancellationToken);
        await _settings.UpsertSettingAsync("MaxRechargeAmount", request.MaxRechargeAmount.ToString("0.##"), "Recharge", cancellationToken);
        await _settings.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(actorUserId, actorUsername, "UPDATE_APP_SETTINGS", nameof(ApplicationSetting), null,
            $"Updated business settings (Lang={lang}, Min={request.MinRechargeAmount}, Max={request.MaxRechargeAmount}).",
            ipAddress, cancellationToken);

        return await GetApplicationSettingsAsync(cancellationToken);
    }

    public async Task<ProviderConfigurationDto> GetProviderConfigurationAsync(CancellationToken cancellationToken = default)
    {
        var config = await _settings.GetDefaultProviderConfigurationAsync(cancellationToken)
            ?? throw new KeyNotFoundException("Default provider configuration not found.");

        return new ProviderConfigurationDto(
            config.ProviderId,
            config.Provider.Name,
            config.Provider.ProviderCode,
            config.Provider.IsSandbox,
            config.BaseUrl,
            config.AuthType,
            HasApiKey: !string.IsNullOrEmpty(config.EncryptedApiKey),
            HasApiSecret: !string.IsNullOrEmpty(config.EncryptedApiSecret),
            config.RechargeEndpoint,
            config.BalanceEndpoint,
            config.StatusEndpoint,
            config.CallbackUrl,
            config.TimeoutSeconds,
            config.UpdatedAtUtc);
    }

    public async Task<ProviderConfigurationDto> UpdateProviderConfigurationAsync(
        UpdateProviderConfigurationRequest request,
        Guid actorUserId,
        string actorUsername,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        var config = await _settings.GetDefaultProviderConfigurationAsync(cancellationToken)
            ?? throw new KeyNotFoundException("Default provider configuration not found.");

        if (request.TimeoutSeconds < 5 || request.TimeoutSeconds > 180)
            throw new ArgumentException("Timeout must be between 5 and 180 seconds.");

        config.Provider.Name = request.ProviderName.Trim();
        config.Provider.IsSandbox = request.IsSandbox;
        config.BaseUrl = request.BaseUrl.Trim();
        config.AuthType = request.AuthType;
        config.RechargeEndpoint = request.RechargeEndpoint.Trim();
        config.BalanceEndpoint = request.BalanceEndpoint.Trim();
        config.StatusEndpoint = request.StatusEndpoint.Trim();
        config.CallbackUrl = string.IsNullOrWhiteSpace(request.CallbackUrl) ? null : request.CallbackUrl.Trim();
        config.TimeoutSeconds = request.TimeoutSeconds;
        config.UpdatedAtUtc = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(request.ApiKey))
            config.EncryptedApiKey = _secretProtector.Protect(request.ApiKey.Trim());

        if (!string.IsNullOrWhiteSpace(request.ApiSecret))
            config.EncryptedApiSecret = _secretProtector.Protect(request.ApiSecret.Trim());

        await _settings.UpsertSettingAsync("SandboxModeEnabled", request.IsSandbox ? "true" : "false", "Provider", cancellationToken);
        await _settings.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(actorUserId, actorUsername, "UPDATE_PROVIDER_CONFIG", nameof(ProviderConfiguration),
            config.Id.ToString(), $"Updated provider '{config.Provider.Name}' (Sandbox={config.Provider.IsSandbox}).",
            ipAddress, cancellationToken);

        return await GetProviderConfigurationAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OperatorDto>> GetOperatorsAsync(CancellationToken cancellationToken = default)
    {
        var ops = await _settings.GetOperatorsAsync(cancellationToken);
        return ops.Select(o => new OperatorDto(
            o.Id, o.Code, o.Name, o.BanglaName, o.DefaultPrefixes,
            o.MinPrepaidAmount, o.MaxPrepaidAmount, o.MinPostpaidAmount, o.MaxPostpaidAmount, o.IsActive)).ToList();
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetAuditLogsAsync(int take = 100, CancellationToken cancellationToken = default)
    {
        var logs = await _settings.GetRecentAuditLogsAsync(Math.Clamp(take, 1, 500), cancellationToken);
        return logs.Select(l => new AuditLogDto(
            l.Id, l.Username, l.Action, l.EntityName, l.EntityId, l.Details, l.IpAddress, l.CreatedAtUtc)).ToList();
    }

    public async Task<HealthStatusDto> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        var dbConnected = await _settings.CanConnectDatabaseAsync(cancellationToken);
        var mode = "Sandbox (Awaiting Live Provider Docs)";
        if (dbConnected)
        {
            var cfg = await _settings.GetDefaultProviderConfigurationAsync(cancellationToken);
            if (cfg != null)
            {
                mode = cfg.Provider.IsSandbox
                    ? "Sandbox Test Mode"
                    : string.IsNullOrWhiteSpace(cfg.BaseUrl) ? "Live Mode (Not Configured)" : "Live Mode (Configured)";
            }
        }
        return new HealthStatusDto(dbConnected ? "Healthy" : "Degraded", dbConnected, mode, DateTime.UtcNow);
    }
}
