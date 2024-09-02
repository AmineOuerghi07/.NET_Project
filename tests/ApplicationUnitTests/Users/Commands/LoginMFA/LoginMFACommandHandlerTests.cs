
using Application.Abstractions;
using Application.Users.Commands.Login;
using Application.Users.Commands.LoginMfa;
using Application.Users.Commands.RefreshToken;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Enum;
using Domain.Repositories;
using Domain.ValueObjects;
using ErrorOr;
using FluentAssertions;
using NSubstitute;

namespace ApplicationUnitTests.Users.Commands.LoginMFA
{
    public class LoginMFACommandHandlerTests
    {
        private readonly IMfaProvider _mfaProviderMock = Substitute.For<IMfaProvider>();
        private readonly IJwtProvider _jwtProviderMock = Substitute.For<IJwtProvider>();
        private readonly IUnitOfWork _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        private readonly LoginMfaCommandHandler _handler;

        private static User User = new User(
            new Guid(),
            Username.Create("test").Value,
            Email.Create("test@test.com").Value,
            RefreshToken.Create("TEST").Value,
            Password.Create("Test123*").Value,
            RefreshTokenExpiry.Create(DateTime.UtcNow.AddDays(1)).Value,
            Status.Create(UserStatus.Admin).Value,
            UserSecretTFA.Create("TEST").Value,
            MultiFactorAuthentifiacation.Create(false).Value
        );

        public LoginMFACommandHandlerTests()
        {
            _handler = new LoginMfaCommandHandler(_mfaProviderMock, _jwtProviderMock, _unitOfWorkMock);
        }

        [Fact]
        public async Task Handle_ShouldReturnInvalidCredentials_WhenValidationFails()
        {
            // Arrange
            string token = "jwt_token";
            string refreshToken = "valid_refresh_token";
            LoginMfaCommand command = new LoginMfaCommand(Guid.NewGuid(), "invalid_secret", token, refreshToken);
            _mfaProviderMock.ValidateTwoFactorPin(command.Id, command.GoogleSecret).Returns((User)null);

            // Act
            ErrorOr<LoginResponse> result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(Errors.Authentication.InvalidCrendentials, result.FirstError);
        }


        [Fact]
        public async Task Handle_ValidMfaPin_ValidRefreshToken_ReturnsLoginResponse()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            string googleSecret = "valid_google_secret";
            string token = "jwt_token";
            string refreshToken = "valid_refresh_token";
            LoginMfaCommand command = new LoginMfaCommand(userId, googleSecret, token, refreshToken);
            User user = new User(
                userId,
                Username.Create("testuser").Value,
                Email.Create("test@example.com").Value,
                RefreshToken.Create("valid_refresh_token").Value,
                Password.Create("password123*").Value,
                RefreshTokenExpiry.Create(DateTime.UtcNow.AddDays(1)).Value, // valid
                Status.Create(UserStatus.User).Value,
                UserSecretTFA.Create("secret").Value,
                MultiFactorAuthentifiacation.Create(true).Value
            );

            RefreshTokenCommand RefreshToeknCommand = new RefreshTokenCommand(token, refreshToken);

            _mfaProviderMock.ValidateTwoFactorPin(userId, googleSecret).Returns(user);
            _jwtProviderMock.RefreshTokenToUser(RefreshToeknCommand).Returns(new LoginResponse(userId, "test@example.com", "testuser", UserStatus.User, token, refreshToken));
            _unitOfWorkMock.Users.GetByIdAsync(userId, default).Returns(user);
            _jwtProviderMock.GenerateRefreshToken().Returns(refreshToken);
            _jwtProviderMock.GenerateJwt(user).Returns(token);
            // Act
            ErrorOr<LoginResponse> result = await _handler.Handle(command, default);

            // Assert
            result.IsError.Should().BeFalse();
            LoginResponse response = result.Value;
            response.email.Should().Be(user.Email.Value);
            response.username.Should().Be(user.Username.Value);
            response.UserStatus.Should().Be(user.Status.Value);
            response.Token.Should().Be("jwt_token");

            //_unitOfWorkMock.Users.Received(1).Update(User, default);
            //await _unitOfWorkMock.Received(1).CompleteAsync();
        }
    }
}
