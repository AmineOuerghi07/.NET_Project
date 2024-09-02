using Application.Abstractions;
using Application.Abstractions.Messaging;
using Application.Users.Commands.Login;
using Domain.Repositories;
using ErrorOr;

namespace Application.Users.Commands.RefreshToken
{
    internal class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, LoginResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtProvider _jwtProvider;


        public RefreshTokenCommandHandler(IUnitOfWork unitOfWork, IJwtProvider jwtProvider)
        {
            _unitOfWork = unitOfWork;
            _jwtProvider = jwtProvider;
        }

        public async Task<ErrorOr<LoginResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {

            LoginResponse loginResponse = await _jwtProvider.RefreshTokenToUser(request);

            return loginResponse;

        }
    }
}
