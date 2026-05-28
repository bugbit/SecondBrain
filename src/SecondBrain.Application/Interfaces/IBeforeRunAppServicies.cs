using Microsoft.AspNetCore.Builder;

namespace SecondBrain.Application.Interfaces;

public interface IBeforeRunAppServicies
{
    void BeforeRun(WebApplication app);
}

