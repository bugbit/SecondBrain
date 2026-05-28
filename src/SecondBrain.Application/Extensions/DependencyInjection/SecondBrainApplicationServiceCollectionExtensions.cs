using SecondBrain.Application.Interfaces;
using SecondBrain.Application.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static class SecondBrainApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddSecondBrainApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IConfigureServices, ConfigureServices>();
        services.AddScoped<IBeforeRunAppServicies, BeforeRunAppServicies>();

        return services;
    }
}