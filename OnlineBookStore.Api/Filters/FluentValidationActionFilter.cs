using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OnlineBookStore.Api.Filters;

public class FluentValidationActionFilter : IAsyncActionFilter
{
    private readonly ILogger<FluentValidationActionFilter> _logger;

    public FluentValidationActionFilter(ILogger<FluentValidationActionFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
            {
                continue;
            }

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
            {
                continue;
            }

            var validationContext = new ValidationContext<object>(argument);
            var validationResult = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

            if (!validationResult.IsValid)
            {
                foreach (var failure in validationResult.Errors)
                {
                    var key = string.IsNullOrWhiteSpace(failure.PropertyName) ? "Request" : failure.PropertyName;
                    if (!errors.TryGetValue(key, out var messages))
                    {
                        messages = [];
                        errors[key] = messages;
                    }

                    messages.Add(failure.ErrorMessage);
                }
            }
        }

        if (errors.Count > 0)
        {
            _logger.LogWarning(
                "Validation failed for {Method} {Path}. Fields: {Fields}",
                context.HttpContext.Request.Method,
                context.HttpContext.Request.Path,
                string.Join(", ", errors.Keys));

            var problemDetails = new ValidationProblemDetails(
                errors.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToArray()))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validasiya xətası",
                Detail = "Göndərilən məlumatlar etibarsızdır.",
                Instance = context.HttpContext.Request.Path
            };

            context.Result = new BadRequestObjectResult(problemDetails);
            return;
        }

        await next();
    }
}
