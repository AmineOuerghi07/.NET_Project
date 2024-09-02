

using Application.Abstractions;
using Infrastracture.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastracture
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastracture(this IServiceCollection services)
        {
    //        services.AddSingleton<IJwtProvider,JwtProvider> ();

            return services;



        }
    }
}
