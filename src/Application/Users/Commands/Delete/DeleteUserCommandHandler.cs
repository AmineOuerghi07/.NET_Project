using Application.Abstractions.Messaging;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Repositories;
using ErrorOr;

namespace Application.Users.Commands.Delete
{
    internal class DeleteUserCommandHandler : ICommandHandler<DeleteUserCommand, bool>

    {

        private readonly IUnitOfWork _unitOfWork;

        public DeleteUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }



        public async Task<ErrorOr<bool>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            User? userFromDataBase = await _unitOfWork.Users.GetByIdAsync(request.id);
            if (userFromDataBase is null)
            {
                return Errors.User.UserNotFound;
            }
            _unitOfWork.Users.DeleteById(userFromDataBase);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
