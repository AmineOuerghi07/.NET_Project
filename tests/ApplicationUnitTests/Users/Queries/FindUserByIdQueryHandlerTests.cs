using Application.Users.Commands.Delete;
using Application.Users.Querys;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;


namespace ApplicationUnitTests.Users.Queries
{
    public class FindUserByIdQueryHandlerTests
    {
        private static FindUserByIdQuery Query = new FindUserByIdQuery(new Guid());

        private FindUserByIdQueryHandler _handler;

        private readonly IUnitOfWork _unitOfWorkMock;

        public FindUserByIdQueryHandlerTests()
        {
            _unitOfWorkMock = Substitute.For<IUnitOfWork>();
            _handler = new FindUserByIdQueryHandler(_unitOfWorkMock);
        }

        [Fact]
        public async void FindUserByIdQueryHandler_UserNotFound_ShouldReturnUserNotFoundError()
        {
            // Arrange

            _unitOfWorkMock.Users.GetByIdAsync(Arg.Is<Guid>(id => id != Query.id)).ReturnsNull();

            // Act

            var result = await _handler.Handle(Query, default);

            // Assert

            result.FirstError.Should().Be(Errors.User.UserNotFound);
        }

        [Fact]
        public async void FindUserByIdQueryHandler_UserFound_ShouldReturnEmptyErrors()
        {
            // Arrange

            _unitOfWorkMock.Users.GetByIdAsync(Arg.Is<Guid>(id => id == Query.id)).Returns(new User());

            // Act

            var result = await _handler.Handle(Query, default);

            // Assert

            result.ErrorsOrEmptyList.Should().BeEmpty();
        }
    }
}
