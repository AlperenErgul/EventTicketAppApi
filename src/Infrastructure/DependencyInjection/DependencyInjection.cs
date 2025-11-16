using Application.Interfaces.Repositories;
using EventTicketAppApi.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Repository'leri ekle
            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }
    }
}