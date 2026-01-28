using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using InventorySystem.Controllers;

public class TokenValidationFilter : IActionFilter
{
    private readonly BaseController _baseController;

    public TokenValidationFilter(TokenValidationService tokenValidationService, IHttpContextAccessor httpContextAccessor)
    {
        _baseController = new BaseController(tokenValidationService, httpContextAccessor);
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!_baseController.ValidateToken(out string errorMessage))
        {
            context.Result = new UnauthorizedObjectResult(new { statusCode = 401, message = errorMessage });
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }

}
