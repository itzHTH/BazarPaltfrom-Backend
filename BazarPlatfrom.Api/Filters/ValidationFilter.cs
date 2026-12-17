using BazarPlatform.Application.Common;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BazarPlatfrom.Api.Filters;

public class ValidationFilter : IAsyncActionFilter
{

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null) continue;
            
            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType()); // Get Param Type And Create IValidator<ParamType>
            if (context.HttpContext.RequestServices.GetService(validatorType) is IValidator validator)
            {
                var validationContext = new ValidationContext<object>(argument);
                var validationResult = await validator.ValidateAsync(validationContext);

                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToList()
                        );
                    
                    var response = ApiResponse<object>.Failure("Data Validation Error", errors);
                    context.Result = new BadRequestObjectResult(response);
                    return;
                    
                }
                
            }
        }
        
        await next();
    }
}