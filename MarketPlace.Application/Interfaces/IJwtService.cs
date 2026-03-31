using MarketPlace.Domain.Entities;
using System.Security.Claims;

namespace MarketPlace.Domain.Interfaces
{
    public interface IJwtService
    {
        string CreateToken(ApplicationUser user);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
