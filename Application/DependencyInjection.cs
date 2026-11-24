using Application.Features.AssetClasses;
using Application.Features.Assets;
using Application.Features.Stages;
using Application.Features.Warehouses;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAssetService, AssetService>();
        services.AddScoped<IAssetClassService, AssetClassService>();
        services.AddScoped<IStageService, StageService>();
        services.AddScoped<IWarehouseService, WarehouseService>();

        return services;
    }
}
