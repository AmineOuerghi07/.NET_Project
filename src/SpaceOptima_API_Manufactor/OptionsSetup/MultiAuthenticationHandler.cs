using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using SpaceOptima_API_Manufactor.Constants;
using System.Text.Encodings.Web;

namespace SpaceOptima_API_Manufactor.OptionsSetup
{
    public class MultiAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public MultiAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock)
            : base(options, logger, encoder, clock)
        {
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            AuthenticateResult
            result = await Context.AuthenticateAsync(ConstantStrings.OktaBearer);
            if (result.Succeeded)
            {


                return result;

            }
            result = await Context.AuthenticateAsync(ConstantStrings.JWTBearer);

            if (result.Succeeded)
            {


                return result;

            }


            return AuthenticateResult.Fail(ConstantStrings.Authentication_failed);
        }
    }

}
