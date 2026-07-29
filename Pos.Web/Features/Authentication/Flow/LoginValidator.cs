namespace Pos.Web.Features.Authentication.Flow;

public static class LoginValidator
{
    public static IReadOnlyList<string> Validate(LoginCommand command)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(command.Username))
            errors.Add("Username is required.");

        if (string.IsNullOrWhiteSpace(command.Password))
            errors.Add("Password is required.");

        return errors;
    }
}
