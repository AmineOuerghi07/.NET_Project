using Domain.Enum;

namespace SpaceOptima_API_Manufactor.DTOs
{
    public record UserDTO(string username, string email, UserStatus status, bool multiFactorAuthentifiacation);

}
