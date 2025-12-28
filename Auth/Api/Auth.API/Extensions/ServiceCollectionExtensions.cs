using Auth.Application.Contracts.Authentication;
using Auth.Persistence.Services;

namespace Auth.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddJwtServices(this IServiceCollection services)
        {
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            return services;
        }
    }
}
