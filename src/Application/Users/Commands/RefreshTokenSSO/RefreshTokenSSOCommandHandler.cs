using Application.Abstractions;
using Application.Abstractions.Messaging;
using Application.Constants;
using Application.Users.Commands.Login;
using Application.Users.Commands.LoginSSO;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using ErrorOr;
using FluentResults;
using Microsoft.AspNetCore.DataProtection;

namespace Application.Users.Commands.RefreshTokenSSO
{
    public class RefreshTokenSSOCommandHandler : ICommandHandler<RefreshTokenSSOCommand, LoginResponse>
    {
        private readonly IOktaProvider _Oktaprovider;

        private readonly IUnitOfWork _unitOfWork;

        private readonly IDataProtector _dataProtector;
        public RefreshTokenSSOCommandHandler(IOktaProvider oktaprovider, IUnitOfWork unitOfWork, IDataProtectionProvider dataProtectionProvider)
        {
            _Oktaprovider = oktaprovider;
            _unitOfWork = unitOfWork;
            _dataProtector = dataProtectionProvider.CreateProtector(ConstantsKeys.REFRESH_KEY);
        }


        //--dataBASE V
        public async Task<ErrorOr<LoginResponse>> Handle(RefreshTokenSSOCommand request, CancellationToken cancellationToken)
        {
            Result<Email> emailResult = Email.Create(request.Email);
            string refreshTokenUnprotected = _dataProtector.Unprotect(request.RefreshToken);
            User? user = await _unitOfWork.Users.GetByEmailAsync(emailResult.Value);
            if (user == null || user.RefreshToken.Value != refreshTokenUnprotected)
            {
                return Errors.Authentication.InvalidCrendentials;
            }
            OktaResponse response = await _Oktaprovider.RefreshToken(refreshTokenUnprotected);

            if (response is null)
            {
                return Errors.Authentication.InvalidCrendentials;
            }
            Result<RefreshTokenExpiry> refreshTokenExpiryResult = RefreshTokenExpiry.Create(response.ExpiresAt);
            Result<Domain.ValueObjects.RefreshToken> refreshTokenResult = Domain.ValueObjects.RefreshToken.Create(response.RefreshToken);
            user.UpdateRefershTokenProperty(refreshTokenResult.Value, refreshTokenExpiryResult.Value);
            _unitOfWork.Users.Update(user, cancellationToken);
            await _unitOfWork.CompleteAsync();

            string CryptedRefreshToken = _dataProtector.Protect(user.RefreshToken.Value);

            LoginResponse loginResponse = new LoginResponse(user.Id, user.Email.Value, user.Username.Value, user.Status.Value, response.AccessToken, CryptedRefreshToken);
            return loginResponse;

        }
    }
}
