using Application.Features.EventTypes;
using Application.Features.MoveTypes;
using Application.Interfaces.Repositories;
using Application.Interfaces.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IAssetClassRepository, AssetClassRepository>();
        services.AddScoped<IStageRepository, StageRepository>();
        services.AddScoped<IWarehouseRepository, WarehouseRepository>();
        services.AddScoped<IPlaceRepository, PlaceRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IEventTypeService, EventTypeService>();
        services.AddScoped<IMoveTypeService, MoveTypeService>();

        return services;
    }
}
