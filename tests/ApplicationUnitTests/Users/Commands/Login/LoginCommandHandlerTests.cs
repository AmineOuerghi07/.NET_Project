

using Application.Abstractions;
using Application.Users.Commands.Login;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Enum;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;
using NSubstitute;

namespace ApplicationUnitTests.Users.Commands.Login
{
    public class LoginCommandHandlerTests
    {
        private readonly IUnitOfWork _unitOfWorkMock;
        private readonly IJwtProvider _jwtProviderMock;
        private readonly IDataProtector _dataProtector;
        private readonly LoginCommandHandler _handler;
        public LoginCommandHandlerTests()
        {
            _unitOfWorkMock = Substitute.For<IUnitOfWork>();
            _jwtProviderMock = Substitute.For<IJwtProvider>();
            _dataProtector = Substitute.For<IDataProtector>();
            _handler = new LoginCommandHandler(_unitOfWorkMock, _jwtProviderMock, _dataProtector);
        }

        [Fact]
        public async Task Handle_UserNotFound_ReturnsInvalidCredentialsError()
        {
            // Arrange

            LoginCommand command = new LoginCommand("test@example.com", "password");
            _unitOfWorkMock.Users.GetByEmailAsync(Arg.Any<Email>(), Arg.Any<CancellationToken>())
                .Returns((User)null);

            // Act
            ErrorOr.ErrorOr<LoginResponse> result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.Errors.Should().ContainSingle(e => e == Errors.Authentication.InvalidCrendentials);
        }
        [Fact]
        public async Task Handle_IncorrectPassword_ReturnsInvalidCredentialsError()
        {
            // Arrange
            LoginCommand command = new LoginCommand("test@example.com", "wrongpassword");
            User user = new User(
              Guid.NewGuid(),
            Username.Create("testuser").Value,
            Email.Create("test@example.com").Value,
            RefreshToken.Create("refresh_token").Value,
            Password.Create(BCrypt.Net.BCrypt.EnhancedHashPassword("password")).Value,
            RefreshTokenExpiry.Create(DateTime.UtcNow.AddDays(1)).Value,
            Status.Create(UserStatus.User).Value,
            UserSecretTFA.Create("secret").Value,
            MultiFactorAuthentifiacation.Create(false).Value
            );
            _unitOfWorkMock.Users.GetByEmailAsync(Arg.Any<Email>(), Arg.Any<CancellationToken>())
                .Returns(user);

            // Act
            ErrorOr.ErrorOr<LoginResponse> result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.Errors.Should().ContainSingle(e => e == Errors.Authentication.InvalidCrendentials);
        }
        [Fact]
        public async Task Handle_SuccessfulLogin_ReturnsLoginResponse()
        {
            // Arrange
            LoginCommand command = new LoginCommand("test@example.com", "password");
            User user = new User(
                Guid.NewGuid(),
                Username.Create("testuser").Value,
                Email.Create("test@example.com").Value,
                RefreshToken.Create("refresh_token").Value,
                Password.Create(BCrypt.Net.BCrypt.EnhancedHashPassword("password")).Value,
                RefreshTokenExpiry.Create(DateTime.UtcNow.AddDays(1)).Value,
                Status.Create(UserStatus.User).Value,
                UserSecretTFA.Create("secret").Value,
                MultiFactorAuthentifiacation.Create(false).Value
            );
            _unitOfWorkMock.Users.GetByEmailAsync(Arg.Any<Email>(), Arg.Any<CancellationToken>())
                .Returns(user);
            _jwtProviderMock.GenerateJwt(Arg.Any<User>()).Returns("jwt_token");
            _jwtProviderMock.GenerateRefreshToken().Returns("refresh_token");

            // Act
            ErrorOr.ErrorOr<LoginResponse> result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeFalse();
            LoginResponse loginResponse = result.Value;
            loginResponse.email.Should().Be(user.Email.Value);
            loginResponse.username.Should().Be(user.Username.Value);
            loginResponse.UserStatus.Should().Be(user.Status.Value);
            loginResponse.Token.Should().Be("jwt_token");
        }

    }
}
