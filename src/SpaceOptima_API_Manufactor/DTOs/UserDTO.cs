using Domain.Enum;

namespace SpaceOptima_API_Manufactor.DTOs
{
    public record UserDTO(Guid id, string username, string email, string refreshToken, string password, DateTime refreshTokenExpiry, UserStatus status, string userSecretTFA, bool multiFactorAuthentifiacation);

}
