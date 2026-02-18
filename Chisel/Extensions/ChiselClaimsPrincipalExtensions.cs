using System.Security.Claims;
using Chisel.Constants;

namespace Chisel.Extensions;

public static class ChiselClaimsPrincipalExtensions
{
    extension(ClaimsPrincipal user)
    {
        public Guid GetUserId()
        {
            var value = GetClaimValue(user, ChiselClaimTypes.UserId);
            return string.IsNullOrEmpty(value)
                ? Guid.Empty
                : Guid.Parse(value);
        }

        public string? GetClient()
            => GetClaimValue(user, ChiselClaimTypes.Client);

        public string? GetDevice()
            => GetClaimValue(user, ChiselClaimTypes.Device);
    }

    //TODO: Find a way to either retrieve this such that it won't desync with the base or change this entirely
    private static string? GetClaimValue(ClaimsPrincipal user, string claimType)
        => user.Claims.FirstOrDefault(claim => claim.Type.Equals(claimType, StringComparison.OrdinalIgnoreCase))
            ?.Value;
}