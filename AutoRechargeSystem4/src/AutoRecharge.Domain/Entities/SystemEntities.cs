using AutoRecharge.Domain.Enums;

namespace AutoRecharge.Domain.Entities;

public class Operator
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty; // GP, ROBI, BL, AIRTEL, TT
    public string Name { get; set; } = string.Empty;
    public string BanglaName { get; set; } = string.Empty;
    public string DefaultPrefixes { get; set; } = string.Empty; // Comma-separated e.g. "017,013"
    public decimal MinPrepaidAmount { get; set; } = 10.00m;
    public decimal MaxPrepaidAmount { get; set; } = 10000.00m;
    public decimal MinPostpaidAmount { get; set; } = 10.00m;
    public decimal MaxPostpaidAmount { get; set; } = 50000.00m;
    public bool IsActive { get; set; } = true;
}

public class RechargeProvider
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string ProviderCode { get; set; } = string.Empty;
    public bool IsSandbox { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<ProviderConfiguration> Configurations { get; set; } = new List<ProviderConfiguration>();
}

public class ProviderConfiguration
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProviderId { get; set; }
    public RechargeProvider Provider { get; set; } = null!;
    public string BaseUrl { get; set; } = string.Empty;
    public ProviderAuthType AuthType { get; set; } = ProviderAuthType.BearerToken;
    public string? EncryptedApiKey { get; set; }
    public string? EncryptedApiSecret { get; set; }
    public string RechargeEndpoint { get; set; } = string.Empty;
    public string BalanceEndpoint { get; set; } = string.Empty;
    public string StatusEndpoint { get; set; } = string.Empty;
    public string? CallbackUrl { get; set; }
    public int TimeoutSeconds { get; set; } = 30;
    public bool IsDefault { get; set; } = true;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class ApplicationSetting
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public string? Description { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AuditLog
{
    public long Id { get; set; }
    public Guid? UserId { get; set; }
    public string Username { get; set; } = "SYSTEM";
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? TargetUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Severity { get; set; } = "Info";
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
