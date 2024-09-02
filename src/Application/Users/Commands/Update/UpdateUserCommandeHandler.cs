using Application.Abstractions.Messaging;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using ErrorOr;
using FluentResults;

namespace Application.Users.Commands.Update
{
    internal class UpdateUserCommandeHandler : ICommandHandler<UpdateUserCommand, User>
    {

        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserCommandeHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<User>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            User? userFromDataBase = await _unitOfWork.Users.GetByIdAsync(request.UserId);
            if (userFromDataBase is null)
            {
                return Errors.User.UserNotFound;
            }
            Result<Username> usernameResult = Username.Create(request.Username);
            Result<Status> statusResult = Status.Create(userFromDataBase.Status.Value);
            Result<Domain.ValueObjects.RefreshToken> refreshTokenResult = Domain.ValueObjects.RefreshToken.Create(userFromDataBase.RefreshToken.Value);
            Result<RefreshTokenExpiry> refreshTokenExpiryResult = RefreshTokenExpiry.Create(userFromDataBase.RefreshTokenExpiry.Value);
            Result<Password> passwordResult = Password.Create(BCrypt.Net.BCrypt.EnhancedHashPassword(request.Password));
            Result<UserSecretTFA> userSecretTFAResult = UserSecretTFA.Create(userFromDataBase.UserSecretTFA.Value);
            Result<MultiFactorAuthentifiacation> multiFactorAuthentificationResult = MultiFactorAuthentifiacation.Create(request.MultiFactorAuthentifiacation);
            Result<Email> emailResult = Email.Create(request.Email);

            if (!await _unitOfWork.Users.IsEmailUniqueAsync(emailResult.Value, cancellationToken) && userFromDataBase.Email.Value != request.Email)
            {
                return Errors.User.DuplicateEmail;
            }

            userFromDataBase.UpdateInformation(usernameResult.Value, emailResult.Value, passwordResult.Value, multiFactorAuthentificationResult.Value);


            _unitOfWork.Users.Update(userFromDataBase, cancellationToken);
            await _unitOfWork.CompleteAsync();

            return userFromDataBase;

        }
    }
}
