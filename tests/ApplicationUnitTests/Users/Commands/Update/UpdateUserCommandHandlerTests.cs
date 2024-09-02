using Application.Users.Commands.Delete;
using Application.Users.Commands.Update;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Enum;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationUnitTests.Users.Commands.Update
{
    public class UpdateUserCommandHandlerTests
    {
        // T1 : SUT - Logical component we're testing
        // T2: Scenario - what we're testing
        // T3: Expected outcome - what we expect the logical component to do

        // T1_T2_T3 => Naming convention (pretty good imo)

        private static UpdateUserCommand Command = new UpdateUserCommand(new Guid(), "test", "test@test.com", "test123*", false);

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

        private UpdateUserCommandeHandler _handler;

        private readonly IUnitOfWork _unitOfWorkMock;

        public UpdateUserCommandHandlerTests()
        {
            _unitOfWorkMock = Substitute.For<IUnitOfWork>();
            _handler = new UpdateUserCommandeHandler(_unitOfWorkMock);
        }

        [Fact]
        public async void UpdateUserCommandHandler_UserNotFound_ShouldReturnUserNotFoundError()
        {
            // Arrange

            _unitOfWorkMock.Users.GetByIdAsync(Arg.Is<Guid>(id => id != Command.UserId)).ReturnsNull();

            // Act

            var result = await _handler.Handle(Command, default);

            // Assert

            result.FirstError.Should().Be(Errors.User.UserNotFound);
        }

        [Fact]
        public async void UpdateUserCommandHandler_EmailDuplicated_ShouldReturnEmailDuplicatedError()
        {
            // Arrange
            var InvalidCommand = Command with { Email = "test1@test.com" };


            _unitOfWorkMock.Users.GetByIdAsync(Arg.Is<Guid>(id => id == Command.UserId)).Returns(User); 

            _unitOfWorkMock.Users.IsEmailUniqueAsync(Arg.Is<Email>(e => e.Value == InvalidCommand.Email)).Returns(false);

            // Act

            var result = await _handler.Handle(InvalidCommand, default);

            // Assert

            result.FirstError.Should().Be(Errors.User.DuplicateEmail);
        }

        [Fact]
        public async void UpdateUserCommandHandler_UserUpdated_ShouldReturnNoError()
        {

            _unitOfWorkMock.Users.GetByIdAsync(Arg.Is<Guid>(id => id == Command.UserId)).Returns(User);

            _unitOfWorkMock.Users.IsEmailUniqueAsync(Arg.Is<Email>(e => e.Value == Command.Email)).Returns(false);

            // Act
         
            var result = await _handler.Handle(Command, default);

            // Assert

            result.ErrorsOrEmptyList.Should().BeEmpty();
        }


        [Fact]
        public async void UpdateUserCommandHandler_UserEmailUpdated_ShouldReturnNoError()
        {
            // Arrange

            //var CommandWithValidEmail = new UpdateUserCommand(Command.UserId, Command.Username, "test3@test.com", Command.Password, Command.MultiFactorAuthentifiacation);

            _unitOfWorkMock.Users.GetByIdAsync(Arg.Is<Guid>(id => id == Command.UserId)).Returns(User);

            _unitOfWorkMock.Users.IsEmailUniqueAsync(Arg.Is<Email>(e => e.Value == Command.Email)).Returns(true);

            // Act

            var result = await _handler.Handle(Command, default);

            // Assert

            result.ErrorsOrEmptyList.Should().BeEmpty();
        }
    }
}
