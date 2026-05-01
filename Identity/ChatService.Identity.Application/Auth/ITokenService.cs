using System.Security.Claims;
using ChatService.Identity.Domain.Entities;

namespace ChatService.Identity.Application.Auth;

public interface ITokenService
{
    string CreateAccessToken(ApplicationUser user, IReadOnlyCollection<Claim> extraClaims);
}

