
namespace Infrastracture.Authentication
{
    public class JwtOptions
    {



        public string PrivateKeyPath { get; init; }

        public string PublicKeyPath { get; init; }
        public string Issuer { get; init; }

        public string Audience { get; init; }
    }
}
