using System.Security.Claims;

namespace BlazorApp.Auth;

public static class ClaimsPrincipalExtensions
{
    // Returns the id of the logged in user, or null if no one is logged in.
    public static int? GetUserId(this ClaimsPrincipal user)
    {
        if (user.Identity is null || !user.Identity.IsAuthenticated)
        {
            return null;
        }

        string? userIdAsString = user.FindFirst("Id")?.Value;
        return int.TryParse(userIdAsString, out int userId) ? userId : null;
    }
}
