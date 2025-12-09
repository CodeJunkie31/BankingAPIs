// src/BankingAPI.Infrastructure/DependencyInjection/InfrastructureServiceCollectionExtensions.cs
using BankingAPI.Application.Common.Interfaces;
using BankingAPI.Infrastructure.Data;
using BankingAPI.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BankingAPI.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureLayer(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddSingleton<ISqlConnectionFactory>(
                _ => new SqlConnectionFactory(connectionString));

            services.AddScoped<ICustomerRepository, CustomerRepository>();

            return services;
        }
    }
}



