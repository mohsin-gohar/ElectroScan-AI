using ElectroScanAI.Models.Enums;
using Xunit;

namespace ElectroScanAI.Tests;

public class EnumParsingTests
{
    [Theory]
    [InlineData("admin", UserRole.Admin)]
    [InlineData("ADMIN", UserRole.Admin)]
    [InlineData("Electrician", UserRole.Electrician)]
    [InlineData("company", UserRole.Company)]
    [InlineData("CLIENT", UserRole.Client)]
    public void UserRole_ParsesCaseInsensitively(string input, UserRole expected)
    {
        Assert.True(Enum.TryParse<UserRole>(input, ignoreCase: true, out var role));
        Assert.Equal(expected, role);
    }

    [Fact]
    public void UserRole_HasFourRoles()
    {
        Assert.Equal(4, Enum.GetValues<UserRole>().Length);
    }
}
