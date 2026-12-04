using AutoRecharge.Application.Services;
using AutoRecharge.Infrastructure.Security;
using Xunit;

namespace AutoRecharge.UnitTests;

public class AuthAndSecurityTests
{
    [Fact]
    public void Pbkdf2PasswordHasher_HashesAndVerifiesCorrectly()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var hash = hasher.HashPassword("StrongPass#2026");

        Assert.NotEqual("StrongPass#2026", hash);
        Assert.True(hasher.VerifyPassword("StrongPass#2026", hash));
        Assert.False(hasher.VerifyPassword("WrongPassword", hash));
    }

    [Fact]
    public void Pbkdf2PasswordHasher_GeneratesUniqueSaltsPerHash()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var hash1 = hasher.HashPassword("SamePassword123");
        var hash2 = hasher.HashPassword("SamePassword123");

        Assert.NotEqual(hash1, hash2);
    }

    [Theory]
    [InlineData("")]
    [InlineData("short")]
    [InlineData("1234567")]
    public void ValidatePasswordStrength_RejectsShortPasswords(string password)
    {
        Assert.Throws<ArgumentException>(() => AuthService.ValidatePasswordStrength(password));
    }
}
