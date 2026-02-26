using JobFinder.Business.Administration.Implementations;
using JobFinder.Business.Administration.Interfaces;
using JobFinder.Business.Todo.Implementation;
using JobFinder.Business.Todo.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace JobFinder.Business.Configuration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            // Register your business layer services here
            // For example:
            // services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITodoService, TodoService>();
            services.AddScoped<IAuthService, AuthService>();
            return services;
        }
    }
}
