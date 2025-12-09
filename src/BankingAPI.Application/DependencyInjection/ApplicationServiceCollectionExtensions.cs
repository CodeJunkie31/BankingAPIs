// src/BankingAPI.Application/DependencyInjection/ApplicationServiceCollectionExtensions.cs
using Microsoft.Extensions.DependencyInjection;

namespace BankingAPI.Application.DependencyInjection
{
    public static class ApplicationServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
        {
            // Here we’d register MediatR, validators, etc later.
            return services;
        }
    }
}


