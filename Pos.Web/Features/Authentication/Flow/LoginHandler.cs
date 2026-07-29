using Pos.Core.Shared;
using Pos.Web.Features.Authentication.Core;
using Pos.Web.Features.Authentication.Port;

namespace Pos.Web.Features.Authentication.Flow;

public sealed class LoginHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMessageBus _messageBus;

    public LoginHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IMessageBus messageBus)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _messageBus = messageBus;
    }

    public async Task<User?> HandleAsync(LoginCommand command, CancellationToken ct = default)
    {
        var errors = LoginValidator.Validate(command);
        if (errors.Count > 0)
            return null;

        var user = await _userRepository.GetByUsernameAsync(command.Username, ct);
        if (user is null)
            return null;

        if (!user.IsActive)
            return null;

        if (!_passwordHasher.VerifyPassword(command.Password, user.PasswordHash))
            return null;

        await _messageBus.PublishAsync(new UserLoggedInEvent
        {
            UserId = user.Id,
            Username = user.Username
        }, ct);

        return user;
    }
}
