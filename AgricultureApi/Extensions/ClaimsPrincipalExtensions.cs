using System.Security.Claims;

namespace AgricultureApi.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int? GetUserId(this ClaimsPrincipal principal)
    {
        var userIdClaim = principal?.FindFirst(ClaimTypes.NameIdentifier)
                          ?? principal?.FindFirst("sub")
                          ?? principal?.FindFirst("userId");

        if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId))
        {
            return userId;
        }

        return null;
    }

    public static int GetUserIdOrDefault(this ClaimsPrincipal principal, int defaultValue = 0)
    {
        return principal.GetUserId() ?? defaultValue;
    }
}
