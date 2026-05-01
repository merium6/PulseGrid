using Microsoft.AspNetCore.Identity;

namespace ChatService.Identity.Domain.Entities;

public sealed class ApplicationUser : IdentityUser
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

