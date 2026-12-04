using AutoRecharge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoRecharge.Infrastructure.Persistence;

public class AutoRechargeDbContext : DbContext
{
    public AutoRechargeDbContext(DbContextOptions<AutoRechargeDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Operator> Operators => Set<Operator>();
    public DbSet<RechargeProvider> RechargeProviders => Set<RechargeProvider>();
    public DbSet<ProviderConfiguration> ProviderConfigurations => Set<ProviderConfiguration>();
    public DbSet<ApplicationSetting> ApplicationSettings => Set<ApplicationSetting>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Retailer> Retailers => Set<Retailer>();
    public DbSet<WalletAccount> WalletAccounts => Set<WalletAccount>();
    public DbSet<WalletLedger> WalletLedgers => Set<WalletLedger>();
    public DbSet<RechargeTransaction> Transactions => Set<RechargeTransaction>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<CommissionRule> Commissions => Set<CommissionRule>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("roles");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(255).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Username).HasColumnName("username").HasMaxLength(80).IsRequired();
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(150);
            e.Property(x => x.PhoneNumber).HasColumnName("phone_number").HasMaxLength(30);
            e.Property(x => x.PasswordHash).HasColumnName("password_hash").IsRequired();
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.FailedLoginAttempts).HasColumnName("failed_login_attempts");
            e.Property(x => x.LockoutEndUtc).HasColumnName("lockout_end_utc");
            e.Property(x => x.LastLoginUtc).HasColumnName("last_login_utc");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
            e.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<UserRole>(e =>
        {
            e.ToTable("user_roles");
            e.HasKey(x => new { x.UserId, x.RoleId });
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.RoleId).HasColumnName("role_id");
            e.Property(x => x.AssignedAtUtc).HasColumnName("assigned_at_utc");
            e.HasOne(x => x.User).WithMany(u => u.UserRoles).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Role).WithMany(r => r.UserRoles).HasForeignKey(x => x.RoleId);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_tokens");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.TokenHash).HasColumnName("token_hash").HasMaxLength(256).IsRequired();
            e.Property(x => x.ExpiresAtUtc).HasColumnName("expires_at_utc");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.RevokedAtUtc).HasColumnName("revoked_at_utc");
            e.Property(x => x.ReplacedByTokenHash).HasColumnName("replaced_by_token_hash").HasMaxLength(256);
            e.Property(x => x.CreatedByIp).HasColumnName("created_by_ip").HasMaxLength(64);
            e.HasIndex(x => x.TokenHash).IsUnique();
            e.HasOne(x => x.User).WithMany(u => u.RefreshTokens).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<Operator>(e =>
        {
            e.ToTable("operators");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
            e.Property(x => x.BanglaName).HasColumnName("bangla_name").HasMaxLength(120).IsRequired();
            e.Property(x => x.DefaultPrefixes).HasColumnName("default_prefixes").HasMaxLength(100).IsRequired();
            e.Property(x => x.MinPrepaidAmount).HasColumnName("min_prepaid_amount").HasPrecision(18, 2);
            e.Property(x => x.MaxPrepaidAmount).HasColumnName("max_prepaid_amount").HasPrecision(18, 2);
            e.Property(x => x.MinPostpaidAmount).HasColumnName("min_postpaid_amount").HasPrecision(18, 2);
            e.Property(x => x.MaxPostpaidAmount).HasColumnName("max_postpaid_amount").HasPrecision(18, 2);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<RechargeProvider>(e =>
        {
            e.ToTable("recharge_providers");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
            e.Property(x => x.ProviderCode).HasColumnName("provider_code").HasMaxLength(50).IsRequired();
            e.Property(x => x.IsSandbox).HasColumnName("is_sandbox");
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.HasIndex(x => x.ProviderCode).IsUnique();
        });

        modelBuilder.Entity<ProviderConfiguration>(e =>
        {
            e.ToTable("provider_configurations");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ProviderId).HasColumnName("provider_id");
            e.Property(x => x.BaseUrl).HasColumnName("base_url").HasMaxLength(500);
            e.Property(x => x.AuthType).HasColumnName("auth_type");
            e.Property(x => x.EncryptedApiKey).HasColumnName("encrypted_api_key");
            e.Property(x => x.EncryptedApiSecret).HasColumnName("encrypted_api_secret");
            e.Property(x => x.RechargeEndpoint).HasColumnName("recharge_endpoint").HasMaxLength(255);
            e.Property(x => x.BalanceEndpoint).HasColumnName("balance_endpoint").HasMaxLength(255);
            e.Property(x => x.StatusEndpoint).HasColumnName("status_endpoint").HasMaxLength(255);
            e.Property(x => x.CallbackUrl).HasColumnName("callback_url").HasMaxLength(500);
            e.Property(x => x.TimeoutSeconds).HasColumnName("timeout_seconds");
            e.Property(x => x.IsDefault).HasColumnName("is_default");
            e.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
            e.HasOne(x => x.Provider).WithMany(p => p.Configurations).HasForeignKey(x => x.ProviderId);
        });

        modelBuilder.Entity<ApplicationSetting>(e =>
        {
            e.ToTable("application_settings");
            e.HasKey(x => x.Key);
            e.Property(x => x.Key).HasColumnName("key").HasMaxLength(100);
            e.Property(x => x.Value).HasColumnName("value");
            e.Property(x => x.Category).HasColumnName("category").HasMaxLength(60);
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(255);
            e.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.ToTable("audit_logs");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.Username).HasColumnName("username").HasMaxLength(80);
            e.Property(x => x.Action).HasColumnName("action").HasMaxLength(100);
            e.Property(x => x.EntityName).HasColumnName("entity_name").HasMaxLength(100);
            e.Property(x => x.EntityId).HasColumnName("entity_id").HasMaxLength(100);
            e.Property(x => x.Details).HasColumnName("details");
            e.Property(x => x.IpAddress).HasColumnName("ip_address").HasMaxLength(64);
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        });

        modelBuilder.Entity<Notification>(e =>
        {
            e.ToTable("notifications");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.TargetUserId).HasColumnName("target_user_id");
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(160);
            e.Property(x => x.Message).HasColumnName("message");
            e.Property(x => x.Severity).HasColumnName("severity").HasMaxLength(30);
            e.Property(x => x.IsRead).HasColumnName("is_read");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        });

        modelBuilder.Entity<Retailer>(e =>
        {
            e.ToTable("retailers");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.RetailerCode).HasColumnName("retailer_code").HasMaxLength(40).IsRequired();
            e.Property(x => x.BusinessName).HasColumnName("business_name").HasMaxLength(160).IsRequired();
            e.Property(x => x.OwnerName).HasColumnName("owner_name").HasMaxLength(150).IsRequired();
            e.Property(x => x.PhoneNumber).HasColumnName("phone_number").HasMaxLength(30).IsRequired();
            e.Property(x => x.Username).HasColumnName("username").HasMaxLength(80);
            e.Property(x => x.PasswordHash).HasColumnName("password_hash");
            e.Property(x => x.CommissionRatePercent).HasColumnName("commission_rate_percent").HasPrecision(8, 4);
            e.Property(x => x.SellingRatePercent).HasColumnName("selling_rate_percent").HasPrecision(8, 4);
            e.Property(x => x.CreditLimit).HasColumnName("credit_limit").HasPrecision(18, 2);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.AssignedManagerId).HasColumnName("assigned_manager_id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        });

        modelBuilder.Entity<WalletAccount>(e =>
        {
            e.ToTable("wallet_accounts");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.AccountCode).HasColumnName("account_code").HasMaxLength(60);
            e.Property(x => x.AccountName).HasColumnName("account_name").HasMaxLength(150);
            e.Property(x => x.AccountType).HasColumnName("account_type");
            e.Property(x => x.RetailerId).HasColumnName("retailer_id");
            e.Property(x => x.CurrentBalance).HasColumnName("current_balance").HasPrecision(18, 2);
            e.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(10);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Ignore(x => x.RowVersion);
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        });

        modelBuilder.Entity<WalletLedger>(e =>
        {
            e.ToTable("wallet_ledger");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.WalletAccountId).HasColumnName("wallet_account_id");
            e.Property(x => x.EntryType).HasColumnName("entry_type").HasMaxLength(40);
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
            e.Property(x => x.BalanceBefore).HasColumnName("balance_before").HasPrecision(18, 2);
            e.Property(x => x.BalanceAfter).HasColumnName("balance_after").HasPrecision(18, 2);
            e.Property(x => x.ReferenceType).HasColumnName("reference_type").HasMaxLength(60);
            e.Property(x => x.ReferenceId).HasColumnName("reference_id").HasMaxLength(100);
            e.Property(x => x.Notes).HasColumnName("notes");
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        });

        modelBuilder.Entity<RechargeTransaction>(e =>
        {
            e.ToTable("transactions");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.InternalTransactionNumber).HasColumnName("internal_transaction_number").HasMaxLength(60);
            e.Property(x => x.ClientReference).HasColumnName("client_reference").HasMaxLength(100);
            e.Property(x => x.ProviderTransactionId).HasColumnName("provider_transaction_id").HasMaxLength(120);
            e.Property(x => x.RetailerId).HasColumnName("retailer_id");
            e.Property(x => x.OperatorId).HasColumnName("operator_id");
            e.Property(x => x.MobileNumber).HasColumnName("mobile_number").HasMaxLength(20);
            e.Property(x => x.RechargeType).HasColumnName("recharge_type");
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
            e.Property(x => x.ApiCost).HasColumnName("api_cost").HasPrecision(18, 2);
            e.Property(x => x.SellingPrice).HasColumnName("selling_price").HasPrecision(18, 2);
            e.Property(x => x.Commission).HasColumnName("commission").HasPrecision(18, 2);
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.FailureReason).HasColumnName("failure_reason");
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CompletedAtUtc).HasColumnName("completed_at_utc");
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.ToTable("payments");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.PaymentNumber).HasColumnName("payment_number").HasMaxLength(60);
            e.Property(x => x.RetailerId).HasColumnName("retailer_id");
            e.Property(x => x.PaymentMethod).HasColumnName("payment_method");
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
            e.Property(x => x.ExternalReference).HasColumnName("external_reference").HasMaxLength(120);
            e.Property(x => x.PaymentDateUtc).HasColumnName("payment_date_utc");
            e.Property(x => x.ReceivedByUserId).HasColumnName("received_by_user_id");
            e.Property(x => x.VerificationStatus).HasColumnName("verification_status");
            e.Property(x => x.VerifiedByUserId).HasColumnName("verified_by_user_id");
            e.Property(x => x.VerifiedAtUtc).HasColumnName("verified_at_utc");
            e.Property(x => x.Notes).HasColumnName("notes");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        });

        modelBuilder.Entity<CommissionRule>(e =>
        {
            e.ToTable("commissions");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.RetailerId).HasColumnName("retailer_id");
            e.Property(x => x.OperatorId).HasColumnName("operator_id");
            e.Property(x => x.ApiDiscountPercent).HasColumnName("api_discount_percent").HasPrecision(8, 4);
            e.Property(x => x.RetailerCommissionPercent).HasColumnName("retailer_commission_percent").HasPrecision(8, 4);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        });

        modelBuilder.Entity<Refund>(e =>
        {
            e.ToTable("refunds");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.TransactionId).HasColumnName("transaction_id");
            e.Property(x => x.RefundAmount).HasColumnName("refund_amount").HasPrecision(18, 2);
            e.Property(x => x.Reason).HasColumnName("reason");
            e.Property(x => x.ApprovedByUserId).HasColumnName("approved_by_user_id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        });

        modelBuilder.Entity<Expense>(e =>
        {
            e.ToTable("expenses");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Category).HasColumnName("category").HasMaxLength(100);
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
            e.Property(x => x.PaymentMethod).HasColumnName("payment_method");
            e.Property(x => x.Description).HasColumnName("description");
            e.Property(x => x.RecordedByUserId).HasColumnName("recorded_by_user_id");
            e.Property(x => x.ExpenseDateUtc).HasColumnName("expense_date_utc");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        });
    }
}
