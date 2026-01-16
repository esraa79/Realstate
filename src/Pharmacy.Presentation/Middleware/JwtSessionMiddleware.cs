using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Pharmacy.Presentation.Middleware;

public class JwtSessionMiddleware
{
    private readonly RequestDelegate _next;

    public JwtSessionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var token = context.Session.GetString("JWTToken");
        
        if (!string.IsNullOrEmpty(token) && !context.User.Identity?.IsAuthenticated == true)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadJwtToken(token);
                
                var claims = jsonToken.Claims.ToList();
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
                
                context.User = claimsPrincipal;
            }
            catch
            {
                // Invalid token, clear session
                context.Session.Remove("JWTToken");
            }
        }

        await _next(context);
    }
}

public static class JwtSessionMiddlewareExtensions
{
    public static IApplicationBuilder UseJwtSession(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<JwtSessionMiddleware>();
    }
}
