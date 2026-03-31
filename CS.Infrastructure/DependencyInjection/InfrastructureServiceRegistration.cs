using CS.Application.Queries;
using CS.Domain.Repositories;
using CS.Infrastructure.Data;
using CS.Infrastructure.Queries;
using CS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CS.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<DbConnectionFactory>();

        services.AddScoped<ICarRepository, CarRepository>();
        services.AddScoped<IMovementRepository, MovementRepository>();
        services.AddScoped<ICarInventoryQuery, CarInventoryQuery>();
        services.AddScoped<IMakeRepository, MakeRepository>();
        services.AddScoped<IModelRepository, ModelRepository>();
        services.AddScoped<IModelQuery, ModelQuery>();
        services.AddScoped<IMovementQuery, MovementQuery>();

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        return services;
    }
}