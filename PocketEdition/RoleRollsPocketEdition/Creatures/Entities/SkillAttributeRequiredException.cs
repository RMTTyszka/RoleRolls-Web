using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RoleRollsPocketEdition.Creatures.Entities;

/// <summary>A test of a skill without linked attribute and without a chosen one.</summary>
public class SkillAttributeRequiredException() : Exception("Choose the attribute of this skill test.");

public class SkillAttributeRequiredExceptionFilterAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is SkillAttributeRequiredException)
        {
            context.Result = new BadRequestObjectResult(context.Exception.Message);
            context.ExceptionHandled = true;
        }
    }
}
