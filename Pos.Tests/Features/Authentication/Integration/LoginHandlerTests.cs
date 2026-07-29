using Moq;
using Pos.Core.Shared;
using Pos.Web.Features.Authentication.Core;
using Pos.Web.Features.Authentication.Flow;
using Pos.Web.Features.Authentication.Port;

namespace Pos.Tests.Features.Authentication.Integration;

public class LoginHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<IMessageBus> _messageBusMock;
    private readonly LoginHandler _handler;

    public LoginHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _messageBusMock = new Mock<IMessageBus>();
        _handler = new LoginHandler(_userRepositoryMock.Object, _passwordHasherMock.Object, _messageBusMock.Object);
    }

    [Fact]
    public async Task HandleAsync_ValidCredentials_ReturnsUser()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            PasswordHash = "hashed_password",
            FullName = "Administrator",
            Role = UserRole.Admin,
            IsActive = true
        };

        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(h => h.VerifyPassword("password123", "hashed_password"))
            .Returns(true);

        var command = new LoginCommand("admin", "password123");

        var result = await _handler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal("admin", result.Username);
        Assert.Equal(UserRole.Admin, result.Role);
        _messageBusMock.Verify(
            m => m.PublishAsync(It.IsAny<UserLoggedInEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WrongPassword_ReturnsNull()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            PasswordHash = "hashed_password",
            FullName = "Administrator",
            Role = UserRole.Admin,
            IsActive = true
        };

        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(h => h.VerifyPassword("wrongpassword", "hashed_password"))
            .Returns(false);

        var command = new LoginCommand("admin", "wrongpassword");

        var result = await _handler.HandleAsync(command);

        Assert.Null(result);
        _messageBusMock.Verify(
            m => m.PublishAsync(It.IsAny<UserLoggedInEvent>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleAsync_UserNotFound_ReturnsNull()
    {
        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync("nonexistent", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var command = new LoginCommand("nonexistent", "password123");

        var result = await _handler.HandleAsync(command);

        Assert.Null(result);
        _messageBusMock.Verify(
            m => m.PublishAsync(It.IsAny<UserLoggedInEvent>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleAsync_EmptyUsername_ReturnsNull()
    {
        var command = new LoginCommand("", "password123");

        var result = await _handler.HandleAsync(command);

        Assert.Null(result);
        _userRepositoryMock.Verify(
            r => r.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleAsync_EmptyPassword_ReturnsNull()
    {
        var command = new LoginCommand("admin", "");

        var result = await _handler.HandleAsync(command);

        Assert.Null(result);
        _userRepositoryMock.Verify(
            r => r.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleAsync_InactiveUser_ReturnsNull()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            PasswordHash = "hashed_password",
            FullName = "Administrator",
            Role = UserRole.Admin,
            IsActive = false
        };

        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var command = new LoginCommand("admin", "password123");

        var result = await _handler.HandleAsync(command);

        Assert.Null(result);
        _messageBusMock.Verify(
            m => m.PublishAsync(It.IsAny<UserLoggedInEvent>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
