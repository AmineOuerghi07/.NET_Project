using Application.Abstractions;
using Application.Constants;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Enum;
using Domain.Repositories;
using Domain.ValueObjects;
using ErrorOr;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.DataProtection;

namespace Application.Users.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, ErrorOr<LoginResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private IJwtProvider _jwtProvider;
        private readonly IDataProtector _dataProtector;

        public LoginCommandHandler(IUnitOfWork unitOfWork, IJwtProvider JwtProvider, IDataProtectionProvider dataProtector)
        {
            _unitOfWork = unitOfWork;
            _jwtProvider = JwtProvider;
            _dataProtector = dataProtector.CreateProtector(ConstantsKeys.REFRESH_KEY);
        }
        public async Task<ErrorOr<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            Result<Email> emailResult = Email.Create(request.Email);

            User? userFromDataBase = await _unitOfWork.Users.GetByEmailAsync(emailResult.Value, cancellationToken);

            if (userFromDataBase is null)
            {
                return Errors.Authentication.InvalidCrendentials;
            }
            if (!BCrypt.Net.BCrypt.EnhancedVerify(request.Password, userFromDataBase.Password?.Value))
            {
                return Errors.Authentication.InvalidCrendentials;
            }

            Guid id = userFromDataBase.Id;
            string username = userFromDataBase.Username.Value;
            UserStatus status = userFromDataBase.Status.Value;
            string email = userFromDataBase.Email.Value;
            string token = _jwtProvider.GenerateJwt(userFromDataBase);
            if (userFromDataBase.RefreshToken is null || userFromDataBase.RefreshTokenExpiry.Value < DateTime.UtcNow)
            {
                string refreshToken = _jwtProvider.GenerateRefreshToken();
                Result<Domain.ValueObjects.RefreshToken> RefreshTokenTobeUpdated = Domain.ValueObjects.RefreshToken.Create(refreshToken);
                Result<RefreshTokenExpiry> RefreshTokenExpiryToBeUpdated = RefreshTokenExpiry.Create(DateTime.UtcNow.AddDays(1));
                userFromDataBase.UpdateRefershTokenProperty(RefreshTokenTobeUpdated.Value, RefreshTokenExpiryToBeUpdated.Value);
                _unitOfWork.Users.Update(userFromDataBase, cancellationToken);
                await _unitOfWork.CompleteAsync();
            }

            string CryptedRefreshToken = _dataProtector.Protect(userFromDataBase.RefreshToken.Value);
            LoginResponse loginResponse = new LoginResponse(id, email, username, status, token, CryptedRefreshToken);
            return loginResponse;


        }
    }
}
