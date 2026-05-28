using SecondBrainApp.Components;
using SecondBrain.Application.Interfaces;
using SecondBrain.Common.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<OllamaOptions>(builder.Configuration.GetSection(OllamaOptions.SECTIONKEY));
builder.Services.Configure<RagOptions>(builder.Configuration.GetSection(RagOptions.SECTIONKEY));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSecondBrainApplicationServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope())
{
    var beforeRunAppServicies = scope.ServiceProvider.GetRequiredService<IBeforeRunAppServicies>();

    beforeRunAppServicies.BeforeRun(app);
}

app.Run();