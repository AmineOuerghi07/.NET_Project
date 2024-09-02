

using Application.Abstractions;
using Application.Abstractions.Messaging;
using Application.Constants;
using Application.Users.Commands.Login;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Enum;
using Domain.Repositories;
using Domain.ValueObjects;
using ErrorOr;
using FluentResults;
using Microsoft.AspNetCore.DataProtection;

namespace Application.Users.Commands.LoginSSO
{
    internal class LoginSSOCommandHandler : ICommandHandler<LoginSSOCommand, LoginResponse>
    {
        private readonly IOktaProvider _oktaProvider;

        private readonly IUnitOfWork _unitOfWork;

        private readonly IJwtProvider _jwtProvider;
        private readonly IDataProtector _dataProtector;

        public LoginSSOCommandHandler(IOktaProvider oktaProvider, IUnitOfWork unitOfWork, IJwtProvider jwtProvider, IDataProtectionProvider dataProtector)
        {
            _oktaProvider = oktaProvider;
            _unitOfWork = unitOfWork;
            _jwtProvider = jwtProvider;
            _dataProtector = dataProtector.CreateProtector(ConstantsKeys.REFRESH_KEY);
        }

        public async Task<ErrorOr<LoginResponse>> Handle(LoginSSOCommand request, CancellationToken cancellationToken)
        {
            OktaResponse result = await _oktaProvider.GetToken(request.email, request.password);
            if (result == null)
            {
                return Errors.Authentication.InvalidCrendentials;
            }
            User? user = new User();
            Guid id = new Guid();
            Result<Email> emailResult = Email.Create(request.email);
            if (await _unitOfWork.Users.IsEmailUniqueAsync(emailResult.Value, cancellationToken))
            {
                string username = _oktaProvider.GetUsernameFromEmail(request.email);
                Result<Username> usernameResult = Username.Create(username);
                Result<Status> statusResult = Status.Create(UserStatus.OktaUser);
                Result<Domain.ValueObjects.RefreshToken> refreshTokenResult = Domain.ValueObjects.RefreshToken.Create(result.RefreshToken);
                Result<RefreshTokenExpiry> refreshTokenExpiryResult = RefreshTokenExpiry.Create(DateTime.UtcNow.AddDays(1));
                Result<Password> passwordResult = Password.Create(request.password);
                Result<UserSecretTFA> userSecretTFAResult = UserSecretTFA.Create(_jwtProvider.GenerateRefreshToken());
                Result<MultiFactorAuthentifiacation> multiFactorAuthentificationResult = MultiFactorAuthentifiacation.Create(false);
                Result<Password> passwordResultCrypted = Password.Create(BCrypt.Net.BCrypt.EnhancedHashPassword(request.password));
                user = new User(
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

            }

            else
            {
                user = await _unitOfWork.Users.GetByEmailAsync(emailResult.Value, cancellationToken);
                Result<RefreshTokenExpiry> refreshTokenExpiryResult = RefreshTokenExpiry.Create(result.ExpiresAt);
                Result<Domain.ValueObjects.RefreshToken> refreshTokenResult = Domain.ValueObjects.RefreshToken.Create(result.RefreshToken);
                user.UpdateRefershTokenProperty(refreshTokenResult.Value, refreshTokenExpiryResult.Value);
                _unitOfWork.Users.Update(user, cancellationToken);
                await _unitOfWork.CompleteAsync();
            }
            string CryptedRefreshToken = _dataProtector.Protect(user.RefreshToken.Value);

            LoginResponse loginResponse = new LoginResponse(user.Id, request.email, user.Username.Value, user.Status.Value, result.AccessToken, CryptedRefreshToken);
            return loginResponse;
        }
    }
}
