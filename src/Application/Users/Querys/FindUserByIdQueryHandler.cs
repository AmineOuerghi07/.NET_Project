
using Application.Abstractions.Messaging;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Repositories;
using ErrorOr;
using FluentResults;
using MediatR;

namespace Application.Users.Querys
{
    public class FindUserByIdQueryHandler : IQueryHandler<FindUserByIdQuery, ErrorOr<User>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public FindUserByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }   

         
        public async Task<ErrorOr<User>> Handle(FindUserByIdQuery request, CancellationToken cancellationToken)
        {
            var userFromDataBase = await _unitOfWork.Users.GetByIdAsync(request.id, cancellationToken);
            if (userFromDataBase is null)
            {
                return Errors.User.UserNotFound;
            }
            return userFromDataBase;
        }

      
    }
}
