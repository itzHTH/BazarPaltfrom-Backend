using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using BazarPlatfrom.Api.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace BazarPlatfrom.Api.Authorization.Handlers;

public class VerifiedMemberHandler(UserManager<ApplicationUser> userManager)
    : AuthorizationHandler<VerifiedMemberRequirement>
{
    
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, VerifiedMemberRequirement requirement)
    {
        var user = await _userManager.GetUserAsync(context.User);

        if (user == null)
            return;

        if (!user.IsVerified) 
            return;
        
        if (user.AccountStatus != AccountStatus.Active) 
            return;
        
        context.Succeed(requirement);
    }
}