
using JobFinder.Common.Services.Implementations;
using JobFinder.Common.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace JobFinder.Common.Configuration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Register your business layer services here
            // For example:
            // services.AddScoped<IAuthService, AuthService>();
            services.AddTransient<IEmailService, EmailService>();
            return services;
        }
    }
}
