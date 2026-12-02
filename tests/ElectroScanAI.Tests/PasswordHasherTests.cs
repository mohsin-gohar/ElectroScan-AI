using ElectroScanAI.Services;
using Xunit;

namespace ElectroScanAI.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_ReturnsIterationsSaltAndKey()
    {
        var hash = PasswordHasher.Hash("S3cret!pass");

        var parts = hash.Split('.');
        Assert.Equal(3, parts.Length);
        Assert.Equal("100000", parts[0]);
        Assert.NotEmpty(parts[1]);
        Assert.NotEmpty(parts[2]);
    }

    [Fact]
    public void Verify_AcceptsCorrectPassword()
    {
        var hash = PasswordHasher.Hash("Admin123!");

        Assert.True(PasswordHasher.Verify("Admin123!", hash));
    }

    [Fact]
    public void Verify_RejectsWrongPassword()
    {
        var hash = PasswordHasher.Hash("Admin123!");

        Assert.False(PasswordHasher.Verify("admin123!", hash));
    }

    [Fact]
    public void Hash_UsesRandomSalt()
    {
        var first = PasswordHasher.Hash("same-password");
        var second = PasswordHasher.Hash("same-password");

        Assert.NotEqual(first, second);
        Assert.True(PasswordHasher.Verify("same-password", first));
        Assert.True(PasswordHasher.Verify("same-password", second));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-a-valid-hash")]
    [InlineData("100000.not-base64.not-base64")]
    public void Verify_RejectsMalformedHash(string hash)
    {
        Assert.False(PasswordHasher.Verify("anything", hash));
    }
}
