using AutoRecharge.Domain.Enums;

namespace AutoRecharge.Domain.Entities;

public class Retailer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string RetailerCode { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Username { get; set; }
    public string? PasswordHash { get; set; }
    public decimal CommissionRatePercent { get; set; }
    public decimal SellingRatePercent { get; set; } = 100.0000m;
    public decimal CreditLimit { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid? AssignedManagerId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class WalletAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public WalletAccountType AccountType { get; set; }
    public Guid? RetailerId { get; set; }
    public Retailer? Retailer { get; set; }
    public decimal CurrentBalance { get; set; }
    public string Currency { get; set; } = "BDT";
    public bool IsActive { get; set; } = true;
    public byte[]? RowVersion { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class WalletLedger
{
    public long Id { get; set; }
    public Guid WalletAccountId { get; set; }
    public WalletAccount WalletAccount { get; set; } = null!;
    public string EntryType { get; set; } = string.Empty; // CREDIT, DEBIT, COMMISSION, REFUND, ADJUSTMENT
    public decimal Amount { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public string ReferenceType { get; set; } = string.Empty;
    public string ReferenceId { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class RechargeTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string InternalTransactionNumber { get; set; } = string.Empty;
    public string ClientReference { get; set; } = string.Empty;
    public string? ProviderTransactionId { get; set; }
    public Guid? RetailerId { get; set; }
    public Retailer? Retailer { get; set; }
    public int OperatorId { get; set; }
    public Operator Operator { get; set; } = null!;
    public string MobileNumber { get; set; } = string.Empty;
    public RechargeType RechargeType { get; set; }
    public decimal Amount { get; set; }
    public decimal ApiCost { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal Commission { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Created;
    public string? FailureReason { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }
}

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string PaymentNumber { get; set; } = string.Empty;
    public Guid RetailerId { get; set; }
    public Retailer Retailer { get; set; } = null!;
    public PaymentMethod PaymentMethod { get; set; }
    public decimal Amount { get; set; }
    public string ExternalReference { get; set; } = string.Empty;
    public DateTime PaymentDateUtc { get; set; } = DateTime.UtcNow;
    public Guid ReceivedByUserId { get; set; }
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;
    public Guid? VerifiedByUserId { get; set; }
    public DateTime? VerifiedAtUtc { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class CommissionRule
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? RetailerId { get; set; }
    public int OperatorId { get; set; }
    public decimal ApiDiscountPercent { get; set; }
    public decimal RetailerCommissionPercent { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Refund
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TransactionId { get; set; }
    public RechargeTransaction Transaction { get; set; } = null!;
    public decimal RefundAmount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public Guid ApprovedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Expense
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? Description { get; set; }
    public Guid RecordedByUserId { get; set; }
    public DateTime ExpenseDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
