using Infrastracture.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace SpaceOptima_API_Manufactor.OptionsSetup
{
    public class JwtbearerConfiguration : IConfigureNamedOptions<JwtBearerOptions>
    {
        private readonly JwtOptions _jwtOptions;

        public JwtbearerConfiguration(IOptions<JwtOptions> jwtOptions)
        {
            _jwtOptions = jwtOptions.Value;
        }

        public void Configure(JwtBearerOptions options)
        {
            Configure(Options.DefaultName, options);

        }

        public void Configure(string? name, JwtBearerOptions options)
        {
            RSA rsaKey = RSA.Create();
            string xmlKey = File.ReadAllText(_jwtOptions.PublicKeyPath);
            rsaKey.FromXmlString(xmlKey);
            RsaSecurityKey rsaSecurityKey = new RsaSecurityKey(rsaKey);

            options.TokenValidationParameters = new()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                RequireExpirationTime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.Zero,
                ValidIssuer = _jwtOptions.Issuer,
                ValidAudience = _jwtOptions.Audience,
                IssuerSigningKey = new RsaSecurityKey(rsaKey)
            };

            // This Code is making the server crash because the middleware is already sending the right status code !!!!!

            //options.Events = new JwtBearerEvents
            //{
            //    OnAuthenticationFailed = context =>
            //    {
            //        context.NoResult();
            //        context.Response.StatusCode = 401;
            //        context.Response.ContentType = ConstantStrings.Response_contentType_text_plain;
            //        return context.Response.WriteAsync(context.Exception.ToString());
            //    }
            //};
        }

    }
}
