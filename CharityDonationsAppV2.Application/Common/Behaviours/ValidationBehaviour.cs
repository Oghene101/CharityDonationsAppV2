using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using ValidationException = CharityDonationsAppV2.Application.Common.Exceptions.ValidationException;

namespace CharityDonationsAppV2.Application.Common.Behaviours;

public class ValidationBehaviour<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators,
    ILogger<ValidationBehaviour<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private static string Seperator = new('*', 110);

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any()) return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count == 0) return await next();

        var formattedFailures = string.Join(Environment.NewLine,
            failures.Select(f => !f.PropertyName.Equals("password", StringComparison.CurrentCultureIgnoreCase)
                ? $"""
                   Property: {f.PropertyName}
                   Error: {f.ErrorMessage}
                   Attempted Value: {f.AttemptedValue ?? "null"}

                   """
                : ""));

        var requestName = typeof(TRequest).FullName ?? typeof(TRequest).Name;

        var logMessage = $"""
                          {Seperator}
                           Validation failed for request: {requestName}
                          {Seperator}

                          {formattedFailures}

                          {Seperator}
                          """;

        logger.LogError(logMessage);
        throw new ValidationException(failures);
    }
}