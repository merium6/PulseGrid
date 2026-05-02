using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace PulseGrid.AspNetCore.Keycloak;

public static class PulseGridKeycloakExtensions
{
    /// <summary>
    /// Registers JWT Bearer validation against Keycloak and a fallback policy requiring an authenticated user.
    /// </summary>
    public static IServiceCollection AddPulseGridKeycloakAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<KeycloakAuthOptions>()
            .Bind(configuration.GetSection(KeycloakAuthOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Authority), "Keycloak:Authority is required.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Realm), "Keycloak:Realm is required.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.ClientId), "Keycloak:ClientId is required.")
            .ValidateOnStart();

        var authority = configuration[$"{KeycloakAuthOptions.SectionName}:Authority"]
            ?? throw new InvalidOperationException("Keycloak:Authority is required.");
        var audience = configuration[$"{KeycloakAuthOptions.SectionName}:Audience"];
        var requireHttps = configuration.GetValue($"{KeycloakAuthOptions.SectionName}:RequireHttpsMetadata", true);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority.TrimEnd('/');
                options.RequireHttpsMetadata = requireHttps;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = "preferred_username",
                    RoleClaimType = ClaimTypes.Role,
                    ValidateAudience = !string.IsNullOrWhiteSpace(audience),
                    ValidAudience = string.IsNullOrWhiteSpace(audience) ? null : audience
                };
            });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        return services;
    }

    /// <summary>
    /// In Development only: maps <c>/</c> to redirect (default <c>/swagger</c>) so a browser opened at the site root does not get 401 from the auth fallback policy.
    /// </summary>
    public static WebApplication MapPulseGridDevelopmentOpenApiRootRedirect(
        this WebApplication app,
        string openApiRelativeUrl = "/swagger")
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapGet("/", () => Results.Redirect(openApiRelativeUrl)).AllowAnonymous();
        }

        return app;
    }

    /// <summary>
    /// Maps <c>/health</c> and <c>/keycloak-info</c> (realm + client id from configuration). Both allow anonymous access.
    /// </summary>
    public static WebApplication MapPulseGridKeycloakDiagnostics(this WebApplication app)
    {
        app.MapGet("/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
        app.MapGet("/keycloak-info", (IOptions<KeycloakAuthOptions> opts) =>
        {
            var o = opts.Value;
            return Results.Ok(new { realm = o.Realm, clientId = o.ClientId });
        }).AllowAnonymous();

        return app;
    }
}
