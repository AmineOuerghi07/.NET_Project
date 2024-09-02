using Application.Users.Commands.Delete;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationUnitTests.Users.Commands.Delete
{
    public class DeleteUserCommandHandlerTests
    {
        // T1 : SUT - Logical component we're testing
        // T2: Scenario - what we're testing
        // T3: Expected outcome - what we expect the logical component to do

        // T1_T2_T3 => Naming convention (pretty good imo)

        private static DeleteUserCommand Command = new DeleteUserCommand(new Guid());

        private DeleteUserCommandHandler _handler;

        private readonly IUnitOfWork _unitOfWorkMock;

        public DeleteUserCommandHandlerTests()
        {
            _unitOfWorkMock = Substitute.For<IUnitOfWork>();
            _handler = new DeleteUserCommandHandler(_unitOfWorkMock);
        }

        [Fact]
        public async void DeleteUserCommandHandler_UserNotFound_ShouldReturnUserNotFoundError()
        {
            // Arrange

            _unitOfWorkMock.Users.GetByIdAsync(Arg.Is<Guid>(id => id != Command.id)).ReturnsNull();

            // Act

            var result = await _handler.Handle(Command, default);

            // Assert

            result.FirstError.Should().Be(Errors.User.UserNotFound);
        }

        [Fact]
        public async void DeleteUserCommandHandler_UserDeleted_ShouldReturnTrue()
        {
            // Arrange

            _unitOfWorkMock.Users.GetByIdAsync(Arg.Is<Guid>(id => id == Command.id)).Returns(u => new User());

            // Act

            var result = await _handler.Handle(Command, default);

            // Assert

            result.ErrorsOrEmptyList.Should().BeEmpty();
        }
    }
}
