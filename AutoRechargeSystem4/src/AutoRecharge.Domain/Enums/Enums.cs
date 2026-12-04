namespace AutoRecharge.Domain.Enums;

public enum SystemRole
{
    Admin = 1,
    Manager = 2,
    Employee = 3
}

public enum RechargeType
{
    Prepaid = 1,
    Postpaid = 2
}

public enum TransactionStatus
{
    Created = 1,
    Validated = 2,
    Processing = 3,
    Success = 4,
    Failed = 5,
    Pending = 6,
    Reversed = 7
}

public enum PaymentMethod
{
    Cash = 1,
    Bkash = 2,
    Nagad = 3,
    BankTransfer = 4
}

public enum VerificationStatus
{
    Pending = 1,
    Verified = 2,
    Rejected = 3
}

public enum WalletAccountType
{
    MainBusiness = 1,
    RechargeProvider = 2,
    Retailer = 3,
    Cash = 4,
    Bkash = 5,
    Nagad = 6,
    Bank = 7
}

public enum ProviderAuthType
{
    None = 0,
    ApiKeyHeader = 1,
    BearerToken = 2,
    BasicAuth = 3,
    HmacSignature = 4,
    CustomPayload = 5
}
