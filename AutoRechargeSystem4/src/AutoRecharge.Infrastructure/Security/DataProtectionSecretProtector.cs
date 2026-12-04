using AutoRecharge.Application.Interfaces;
using Microsoft.AspNetCore.DataProtection;

namespace AutoRecharge.Infrastructure.Security;

public sealed class DataProtectionSecretProtector : ISecretProtector
{
    private readonly IDataProtector _protector;

    public DataProtectionSecretProtector(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("AutoRechargeSystem4.ProviderSecrets.v1");
    }

    public string Protect(string plainText) => _protector.Protect(plainText);

    public string Unprotect(string cipherText) => _protector.Unprotect(cipherText);
}
