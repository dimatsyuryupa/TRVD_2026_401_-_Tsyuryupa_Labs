using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using EcoForumAPI.Enums;
using Microsoft.Extensions.Logging;
using ClaimTypes = System.Security.Claims.ClaimTypes;

namespace EcoForumAPI.Attributes;

public class RequireRoleAttribute : Attribute, IAuthorizationFilter
{
    private readonly UserRole[] _allowedRoles;

    public RequireRoleAttribute(params UserRole[] allowedRoles)
    {
        _allowedRoles = allowedRoles;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // Get logger from service provider
        var logger = context.HttpContext.RequestServices.GetService<ILogger<RequireRoleAttribute>>();
        
        // Skip if action has AllowAnonymous attribute
        if (context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any())
        {
            return;
        }

        // Get user role from claims or session
        var userRole = GetUserRole(context.HttpContext);
        
        // Debug logging
        logger?.LogInformation("User authenticated: {IsAuthenticated}", context.HttpContext.User.Identity?.IsAuthenticated);
        logger?.LogInformation("User role: {UserRole}", userRole);
        logger?.LogInformation("Allowed roles: {AllowedRoles}", string.Join(", ", _allowedRoles));
        
        if (!_allowedRoles.Contains(userRole))
        {
            context.Result = new ForbidResult();
        }
    }

    private UserRole GetUserRole(HttpContext httpContext)
    {
        // Check authentication claims from JWT
        if (httpContext.User.Identity?.IsAuthenticated == true)
        {
            var roleClaim = httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(roleClaim) && Enum.TryParse<UserRole>(roleClaim, out var role))
            {
                return role;
            }
        }

        return UserRole.Guest; // Default to Guest
    }
}
