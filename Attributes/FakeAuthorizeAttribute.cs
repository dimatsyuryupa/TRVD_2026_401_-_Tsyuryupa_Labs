using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Reflection;

namespace EcoForumAPI.Attributes;

public class SkipRoleAuthorizationAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        // Skip all authorization checks - just allow access
        // This keeps the attribute visible in Swagger but doesn't enforce anything
        await Task.CompletedTask;
    }
}

public class FakeAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // Do nothing - allow all access
        // This keeps the [Authorize] appearance in Swagger
    }
}
