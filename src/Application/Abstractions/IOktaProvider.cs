

using Application.Users.Commands.LoginSSO;

namespace Application.Abstractions
{
    public interface IOktaProvider
    {
        public Task<OktaResponse> GetToken(string username, string password);
        string GetUsernameFromEmail(string email);
        Task<OktaResponse> RefreshToken(string refreshToken);
    }
}
