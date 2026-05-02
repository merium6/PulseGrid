using PulseGrid.AspNetCore.Keycloak;
using PulseGrid.AspNetCore.Swagger;
using Yarp.ReverseProxy;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddPulseGridSwagger("ChatService.Gateway.API");

builder.Services.AddPulseGridKeycloakAuthentication(builder.Configuration);

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapPulseGridDevelopmentOpenApiRootRedirect();
}

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UsePulseGridSwagger();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapPulseGridKeycloakDiagnostics();

app.MapControllers();

app.MapReverseProxy();

app.Run();
