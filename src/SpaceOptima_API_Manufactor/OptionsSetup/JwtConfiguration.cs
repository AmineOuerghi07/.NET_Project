using Infrastracture.Authentication;
using Microsoft.Extensions.Options;
using SpaceOptima_API_Manufactor.Constants;

namespace SpaceOptima_API_Manufactor.OptionsSetup
{
    public class JwtConfiguration : IConfigureOptions<JwtOptions>
    {


        private readonly IConfiguration _configuration;
        public const string section = ConstantStrings.Bearer_format_Authorization;
        public JwtConfiguration(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void Configure(JwtOptions options)
        {
            _configuration.GetSection(section).Bind(options);
        }
    }
}
