

using Application.Abstractions;
using Application.Abstractions.Messaging;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using ErrorOr;
using FluentResults;
using Result = FluentResults.Result;

namespace Application.Users.Commands.Create
{
    public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, User>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IJwtProvider _jwtProvider;
        public CreateUserCommandHandler(IUnitOfWork unitOfWork, IJwtProvider jwtProvider)
        {
            _unitOfWork = unitOfWork;
            _jwtProvider = jwtProvider;
        }
        public async Task<ErrorOr<User>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            if (request.Email == null)
            {
                return Errors.User.DuplicateEmail;
            }
            Result<Username> usernameResult = Username.Create(request.Username);
            Result<Status> statusResult = Status.Create(request.Status);
            Result<Domain.ValueObjects.RefreshToken> refreshTokenResult = Domain.ValueObjects.RefreshToken.Create(_jwtProvider.GenerateRefreshToken());
            Result<RefreshTokenExpiry> refreshTokenExpiryResult = RefreshTokenExpiry.Create(DateTime.UtcNow.AddDays(1));
            Result<Password> passwordResult = Password.Create(request.Password);
            Result<Email> emailResult = Email.Create(request.Email);
            Result<UserSecretTFA> userSecretTFAResult = UserSecretTFA.Create(_jwtProvider.GenerateRefreshToken());
            Result<MultiFactorAuthentifiacation> multiFactorAuthentificationResult = MultiFactorAuthentifiacation.Create(request.MultiFactorAuthentifiacation);

            Result passwordVerif = passwordResult.ToResult();
            Result emailVerif = emailResult.ToResult();

            if (emailVerif.IsFailed)
            {
                return Errors.User.InvalidEmail;
            }

            if (passwordVerif.IsFailed)
            {
                return Errors.User.PasswordError;
            }

            if (!await _unitOfWork.Users.IsEmailUniqueAsync(emailResult.Value, cancellationToken))
            {
                return Errors.User.DuplicateEmail;
            }

            Result<Password> passwordResultCrypted = Password.Create(BCrypt.Net.BCrypt.EnhancedHashPassword(request.Password));

            User user = new User(
                               Guid.NewGuid(),
                               usernameResult.Value,
                               emailResult.Value,
                               refreshTokenResult.Value,
                               passwordResultCrypted.Value,
                               refreshTokenExpiryResult.Value,
                               statusResult.Value,
                               userSecretTFAResult.Value,
                               multiFactorAuthentificationResult.Value
                           );

            _unitOfWork.Users.Add(user, cancellationToken);
            await _unitOfWork.CompleteAsync();

            return user;

        }
    }
}
