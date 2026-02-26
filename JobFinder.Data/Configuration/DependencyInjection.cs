using JobFinder.Data.Repositories.Administration.Implementations;
using JobFinder.Data.Repositories.Administration.Interfaces;
using JobFinder.Data.Repository.Todo.Implementation;
using JobFinder.Data.Repository.Todo.Interface;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobFinder.Data.Configuration
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers the data layer services with the dependency injection container.
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddRepoServices(this IServiceCollection services)
        {
            // Register your data layer services here
            // For example:
            // services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped<ITodoRepository, TodoRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }
    }
}
