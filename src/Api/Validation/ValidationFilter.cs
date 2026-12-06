using FluentValidation;
using FluentValidation.Results;

using Microsoft.AspNetCore.Http;

namespace Api.Validation;

public sealed class ValidationFilter<T> : IEndpointFilter
    where T : class
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        T? request = context.Arguments
            .OfType<T>()
            .FirstOrDefault();

        if (request is null)
            return await next(context);

        IValidator<T> validator = context.HttpContext.RequestServices
            .GetRequiredService<IValidator<T>>();

        ValidationResult result = await validator.ValidateAsync(
            request,
            context.HttpContext.RequestAborted);

        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(error => error.ErrorMessage)
                        .ToArray());

            return Results.ValidationProblem(errors);
        }

        return await next(context);
    }
}
