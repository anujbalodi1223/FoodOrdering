using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FoodOrdering.Shared.Auth;

public static class AppClaims
{
    public const string Role = "role";
    public const string Name = "name";
}

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return int.TryParse(sub, out var id)
            ? id
            : throw new InvalidOperationException("Token has no valid user id.");
    }

    public static string GetEmail(this ClaimsPrincipal user) =>
        user.FindFirstValue(JwtRegisteredClaimNames.Email) ?? string.Empty;

    public static string GetName(this ClaimsPrincipal user) =>
        user.FindFirstValue(AppClaims.Name) ?? string.Empty;

    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole(Roles.Admin);
}
