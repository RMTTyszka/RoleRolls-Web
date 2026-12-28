using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RoleRollsPocketEdition.Attacks.Services;

namespace RoleRollsPocketEdition.Attacks.Maneuvers;

/// <summary>A maneuver request that the rules do not allow.</summary>
public class CombatManeuverException(string message) : Exception(message);

/// <summary>Returns refused maneuvers and unarmed attacks without a grip as a bad request.</summary>
public class CombatManeuverExceptionFilter : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is CombatManeuverException or UnarmedGripException)
        {
            context.Result = new BadRequestObjectResult(context.Exception.Message);
            context.ExceptionHandled = true;
        }
    }
}
