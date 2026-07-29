namespace Pos.Web.Features.Authentication.Core;

public static class AuthenticationRules
{
    public static bool ValidatePasswordStrength(string password)
    {
        if (string.IsNullOrEmpty(password))
            return false;

        return password.Length >= 6;
    }

    public static bool IsValidUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return false;

        return !username.Contains(' ');
    }

    public static bool CanAccessManagementArea(UserRole role)
    {
        return role == UserRole.Manager || role == UserRole.Admin;
    }
}
