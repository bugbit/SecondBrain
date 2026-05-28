using Microsoft.AspNetCore.Builder;
using SecondBrain.Application.Interfaces;

namespace SecondBrain.Application.Services;

public sealed class BeforeRunAppServicies(IConfigureServices configureServices) : IBeforeRunAppServicies
{
    private readonly IConfigureServices _configureServices = configureServices;

    public void BeforeRun(WebApplication app)
    {
        _configureServices.LogLoadedSettings(app.Logger);
    }
}





