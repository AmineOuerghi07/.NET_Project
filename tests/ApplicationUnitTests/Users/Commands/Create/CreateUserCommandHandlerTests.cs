

using Application.Abstractions;
using Application.Users.Commands.Create;
using Domain.Common.Errors;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using NSubstitute;

namespace ApplicationUnitTests.Users.Commands.Create
{
    public class CreateUserCommandHandlerTests
    {
        // T1 : SUT - Logical component we're testing
        // T2: Scenario - what we're testing
        // T3: Expected outcome - what we expect the logical component to do

        // T1_T2_T3 => Naming convention (pretty good imo)

        private static readonly CreateUserCommand Command = new CreateUserCommand("Test", "test@test.com", "Test123*", false, Domain.Enum.UserStatus.Admin);

        private CreateUserCommandHandler _handler;

        private const string REFRRESH_TOKEN = "AAAAAA";

        private readonly IUnitOfWork _unitOfWorkMock;

        private readonly IJwtProvider _jwtProviderMock;


        public CreateUserCommandHandlerTests()
        {
            _unitOfWorkMock = Substitute.For<IUnitOfWork>();
            _jwtProviderMock = Substitute.For<IJwtProvider>();
            _handler = new CreateUserCommandHandler(_unitOfWorkMock, _jwtProviderMock);
            ;
        }

        [Fact]
        public async void HandleCreateUserCommand_WhenEmailIsInValid_ShouldReturnEmailError()
        {
            // Arrange
            CreateUserCommand invalidCommand = Command with { Email = "" };

            // Act

            ErrorOr.ErrorOr<Domain.Entities.User> result = await _handler.Handle(invalidCommand, default);

            // Assert

            result.FirstError.Should().Be(Errors.User.InvalidEmail);
        }

        [Fact]
        public async void HandleCreateUserCommand_WhenEmailIsUsed_ShouldReturnEmailDuplicateError()
        {
            // Arrange


            CreateUserCommand CreateCommand = Command with { Email = "Test1@test.com" };

            _unitOfWorkMock.Users.IsEmailUniqueAsync(Arg.Is<Email>(e => e.Value == CreateCommand.Email))
                .Returns(false);

            // Act

            ErrorOr.ErrorOr<Domain.Entities.User> result = await _handler.Handle(CreateCommand, default);

            // Assert

            result.FirstError.Should().Be(Errors.User.DuplicateEmail);
        }

        [Fact]
        public async void HandleCreateUserCommand_WhenPasswordInvalid_ShouldReturnErrorPassword()
        {
            // Arrange
            CreateUserCommand invalidCommand = Command with { Password = "123ab" };

            // Act

            ErrorOr.ErrorOr<Domain.Entities.User> result = await _handler.Handle(invalidCommand, default);

            // Assert

            result.FirstError.Should().Be(Errors.User.PasswordError);
        }

        [Fact]
        public async void HandleCreateUserCommand_WhenEmailIsUnique_ShouldReturnUser()
        {
            // Arrange

            _jwtProviderMock.GenerateRefreshToken().Returns(REFRRESH_TOKEN);

            _unitOfWorkMock.Users.IsEmailUniqueAsync(Arg.Is<Email>(e => e.Value == Command.Email))
               .Returns(true);

            // Act

            ErrorOr.ErrorOr<Domain.Entities.User> result = await _handler.Handle(Command, default);

            // Assert

            result.ErrorsOrEmptyList.Should().BeEmpty();
        }
    }
}
