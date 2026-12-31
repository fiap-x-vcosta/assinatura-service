using Application.Abstractions.Gateways;
using Infrastructure.Database;
using Infrastructure.Database.Gateways;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IPlanoGateway, PlanoGateway>();
        services.AddScoped<IAssinaturaGateway, AssinaturaGateway>();
        services.AddScoped<IHistoricoGateway, HistoricoGateway>();
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
