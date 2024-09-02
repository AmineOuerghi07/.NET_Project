
using Application.Abstractions;
using Application.Abstractions.Messaging;
using Application.Users.Commands.Login;
using Application.Users.Commands.RefreshToken;
using Domain.Common.Errors;
using Domain.Repositories;
using ErrorOr;


namespace Application.Users.Commands.LoginMfa
{
    public class LoginMfaCommandHandler : ICommandHandler<LoginMfaCommand, LoginResponse>
    {
        private readonly IMfaProvider _mfaProvider;

        private readonly IJwtProvider _jwtProvider;

        private readonly IUnitOfWork _unitOfWork;


        public LoginMfaCommandHandler(IMfaProvider mfaProvider, IJwtProvider jwtProvider, IUnitOfWork unitOfWork)
        {
            _mfaProvider = mfaProvider;
            _jwtProvider = jwtProvider;
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<LoginResponse>> Handle(LoginMfaCommand request, CancellationToken cancellationToken)
        {
            Domain.Entities.User? user = await _mfaProvider.ValidateTwoFactorPin(request.Id, request.GoogleSecret);
            if (user is null)
            {
                return Errors.Authentication.InvalidCrendentials;
            }

            RefreshTokenCommand command = new RefreshTokenCommand(request.Token, request.RefreshToken);
            LoginResponse? loginResponse = await _jwtProvider.RefreshTokenToUser(command);


            if (loginResponse is null)
            {
                return Errors.Authentication.InvalidCrendentials;
            }

            if (loginResponse.id != request.Id)
            {
                return Errors.Authentication.InvalidCrendentials;
            }

            return loginResponse;


        }
    }
}
