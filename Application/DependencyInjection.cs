using Application.Features.AssetClasses;
using Application.Features.Assets;
using Application.Features.Places;
using Application.Features.Departments;
using Application.Features.EventTypes;
using Application.Features.MoveTypes;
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
        services.AddScoped<IPlaceService, PlaceService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IEventTypeService, EventTypeService>();
        services.AddScoped<IMoveTypeService, MoveTypeService>();

        return services;
    }
}
