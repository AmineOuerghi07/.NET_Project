
using Application.Users.Commands.Login;

using Application.Users.Commands.RefreshToken;

using Domain.Entities;

namespace Application.Abstractions
{
    public interface IJwtProvider
    {
        public string GenerateJwt(User user);

        public string GenerateRefreshToken();

        public Task<LoginResponse> RefreshTokenToUser(RefreshTokenCommand refreshTokenDTO);

    }
}
