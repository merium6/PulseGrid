using PulseGrid.AspNetCore.Keycloak;
using PulseGrid.AspNetCore.Swagger;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddPulseGridSwagger("ChatService.Realtime.API");
builder.Services.AddPulseGridKeycloakAuthentication(builder.Configuration);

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

app.Run();
