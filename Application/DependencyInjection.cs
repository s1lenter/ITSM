using Application.Features.AssetClasses;
using Application.Features.Assets;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAssetService, AssetService>();
        services.AddScoped<IAssetClassService, AssetClassService>();

        return services;
    }
}
