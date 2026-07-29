using Pos.Web.Features.Authentication.Core;

namespace Pos.Tests.Features.Authentication.Unit;

public class AuthenticationRulesTests
{
    [Fact]
    public void ValidatePasswordStrength_ShortPassword_ReturnsFalse()
    {
        var result = AuthenticationRules.ValidatePasswordStrength("ab");

        Assert.False(result);
    }

    [Fact]
    public void ValidatePasswordStrength_ExactlySixChars_ReturnsTrue()
    {
        var result = AuthenticationRules.ValidatePasswordStrength("abcdef");

        Assert.True(result);
    }

    [Fact]
    public void ValidatePasswordStrength_LongerPassword_ReturnsTrue()
    {
        var result = AuthenticationRules.ValidatePasswordStrength("securePassword123");

        Assert.True(result);
    }

    [Fact]
    public void ValidatePasswordStrength_NullPassword_ReturnsFalse()
    {
        var result = AuthenticationRules.ValidatePasswordStrength(null!);

        Assert.False(result);
    }

    [Fact]
    public void ValidatePasswordStrength_EmptyPassword_ReturnsFalse()
    {
        var result = AuthenticationRules.ValidatePasswordStrength(string.Empty);

        Assert.False(result);
    }

    [Fact]
    public void IsValidUsername_EmptyUsername_ReturnsFalse()
    {
        var result = AuthenticationRules.IsValidUsername(string.Empty);

        Assert.False(result);
    }

    [Fact]
    public void IsValidUsername_WhitespaceUsername_ReturnsFalse()
    {
        var result = AuthenticationRules.IsValidUsername("   ");

        Assert.False(result);
    }

    [Fact]
    public void IsValidUsername_NullUsername_ReturnsFalse()
    {
        var result = AuthenticationRules.IsValidUsername(null!);

        Assert.False(result);
    }

    [Fact]
    public void IsValidUsername_UsernameWithSpaces_ReturnsFalse()
    {
        var result = AuthenticationRules.IsValidUsername("john doe");

        Assert.False(result);
    }

    [Fact]
    public void IsValidUsername_ValidUsername_ReturnsTrue()
    {
        var result = AuthenticationRules.IsValidUsername("johndoe");

        Assert.True(result);
    }

    [Fact]
    public void CanAccessManagementArea_CashierRole_ReturnsFalse()
    {
        var result = AuthenticationRules.CanAccessManagementArea(UserRole.Cashier);

        Assert.False(result);
    }

    [Fact]
    public void CanAccessManagementArea_ManagerRole_ReturnsTrue()
    {
        var result = AuthenticationRules.CanAccessManagementArea(UserRole.Manager);

        Assert.True(result);
    }

    [Fact]
    public void CanAccessManagementArea_AdminRole_ReturnsTrue()
    {
        var result = AuthenticationRules.CanAccessManagementArea(UserRole.Admin);

        Assert.True(result);
    }
}
