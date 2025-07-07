

using Domain.Primitives;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class User : Entity
    {


        public User() : base(Guid.Empty) { }

        public void UpdateInformation(Username username, Email email, Password password, MultiFactorAuthentifiacation multiFactorAuthentifiacation)
        {
            Username = username;
            Email = email;
            Password = password;
            MultiFactorAuthentifiacation = multiFactorAuthentifiacation;
        }
        public void SetUserSecret(UserSecretTFA userSecretTfa)
        {
            UserSecretTFA = userSecretTfa;
        }
        public void UpdateRefershTokenProperty(RefreshToken refreshToken, RefreshTokenExpiry refreshTokenExpiry)
        {

            RefreshToken = refreshToken;
            RefreshTokenExpiry = refreshTokenExpiry;
        }

        public User(Guid id, Username username, Email email, RefreshToken refreshToken, Password password, RefreshTokenExpiry refreshTokenExpiry, Status status, UserSecretTFA userSecretTFA, MultiFactorAuthentifiacation multiFactorAuthentifiacation) : base(id)
        {
            Username = username;
            Email = email;
            RefreshToken = refreshToken;
            Password = password;
            RefreshTokenExpiry = refreshTokenExpiry;
            Status = status;
            UserSecretTFA = userSecretTFA;
            MultiFactorAuthentifiacation = multiFactorAuthentifiacation;
        }

        public Username? Username { get; private set; }
        public Email? Email { get; private set; }
        public RefreshToken? RefreshToken { get; private set; }
        public Password? Password { get; private set; }

        public RefreshTokenExpiry? RefreshTokenExpiry { get; private set; }
        public Status? Status { get; private set; }

        public UserSecretTFA? UserSecretTFA { get; private set; }
        public MultiFactorAuthentifiacation? MultiFactorAuthentifiacation { get; private set; }

        public List<UserDevice>? UserDevices;




    }
}
