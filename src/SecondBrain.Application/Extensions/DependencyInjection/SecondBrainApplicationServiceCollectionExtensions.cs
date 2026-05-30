using SecondBrain.Application.Interfaces;
using SecondBrain.Application.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static class SecondBrainApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddSecondBrainApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IConfigureServices, ConfigureServices>();
        services.AddSingleton<IBeforeRunAppServicies, BeforeRunAppServicies>();
        services.AddSingleton<IMarkdownServices, MarkdownServices>();

        return services;
    }
}