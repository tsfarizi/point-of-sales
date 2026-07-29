namespace Pos.Web.Features.Authentication.Port;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}
