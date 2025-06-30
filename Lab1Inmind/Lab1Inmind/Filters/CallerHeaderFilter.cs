namespace Lab1Inmind.Filters;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class CallerHeaderFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var hasCaller = context.HttpContext.Request.Headers.TryGetValue("caller", out var callerValue);

        if (hasCaller && callerValue.ToString().Equals("Unknow", StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new ContentResult
            {
                StatusCode = 400,
                Content = "Blocked: Unknown caller is not allowed."
            };
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
