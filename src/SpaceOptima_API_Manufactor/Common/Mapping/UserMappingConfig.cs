using Domain.Entities;
using Mapster;
using SpaceOptima_API_Manufactor.DTOs;

namespace SpaceOptima_API_Manufactor.Common.Mapping
{
    public class UserMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<User, UserDTO>().Map(dest => dest.id, src => src.Id)
                .Map(dest => dest.email, src => src.Email.Value)
                .Map(dest => dest.password, src => src.Password.Value)
                .Map(dest => dest.refreshToken, src => src.RefreshToken.Value)
                .Map(dest => dest.username, src => src.Username.Value)
                .Map(dest => dest.refreshTokenExpiry, src => src.RefreshTokenExpiry.Value)
                .Map(dest => dest.status, src => src.Status.Value)
                .Map(dest => dest.userSecretTFA, src => src.UserSecretTFA.Value)
                .Map(dest => dest.multiFactorAuthentifiacation, src => src.MultiFactorAuthentifiacation.IsEnabled);
        }
    }
}
