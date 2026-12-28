using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RoleRollsPocketEdition.Attacks.Maneuvers;

/// <summary>A maneuver request that the rules do not allow.</summary>
public class CombatManeuverException(string message) : Exception(message);

/// <summary>Returns refused maneuvers as a bad request.</summary>
public class CombatManeuverExceptionFilter : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is CombatManeuverException exception)
        {
            context.Result = new BadRequestObjectResult(exception.Message);
            context.ExceptionHandled = true;
        }
    }
}
