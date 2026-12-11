using FitCRController;
using FitCRWeb.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// Un contenedor por sesión del navegador (circuito de Blazor), así cada persona tiene su propia sesión iniciada.
builder.Services.AddScoped(_ => new ControllerContainer(new FileHandler()));

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

await app.RunAsync();
