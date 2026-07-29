using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Pos.Web.Features.Authentication.Core;
using Pos.Web.Features.Authentication.Flow;
using Pos.Web.Features.Authentication.Port;

namespace Pos.Web.Api;

public static class AuthApi
{
    public static void MapAuthApi(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/login", async (
            LoginCommand command,
            LoginHandler handler,
            HttpContext ctx) =>
        {
            var user = await handler.HandleAsync(command);
            if (user is null)
                return Results.Unauthorized();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim("FullName", user.FullName),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await ctx.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return Results.Ok(new
            {
                user.Id,
                user.Username,
                user.FullName,
                Role = user.Role.ToString()
            });
        });

        app.MapPost("/api/auth/logout", async (HttpContext ctx) =>
        {
            await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Ok();
        });

        app.MapGet("/api/auth/me", (HttpContext ctx) =>
        {
            if (!ctx.User.Identity?.IsAuthenticated ?? true)
                return Results.Unauthorized();

            var userId = ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = ctx.User.Identity?.Name;
            var fullName = ctx.User.FindFirst("FullName")?.Value;
            var role = ctx.User.FindFirst(ClaimTypes.Role)?.Value;

            return Results.Ok(new
            {
                Id = userId,
                Username = username,
                FullName = fullName,
                Role = role
            });
        });
    }
}
