namespace PulseGrid.AspNetCore.Keycloak;

public sealed class KeycloakAuthOptions
{
    public const string SectionName = "Keycloak";

    /// <summary>Keycloak realm OIDC authority, e.g. http://localhost:8080/realms/pulsegrid</summary>
    public string Authority { get; set; } = "";

    /// <summary>Realm name (for diagnostics; should match the realm segment in Authority).</summary>
    public string Realm { get; set; } = "";

    /// <summary>OIDC client id this service expects (for diagnostics / config).</summary>
    public string ClientId { get; set; } = "";

    /// <summary>Optional access-token audience. Leave empty to skip audience validation.</summary>
    public string? Audience { get; set; }

    public bool RequireHttpsMetadata { get; set; } = true;
}
