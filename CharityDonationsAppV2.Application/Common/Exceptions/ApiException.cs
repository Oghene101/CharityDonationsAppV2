using Grpc.Core;

namespace CharityDonationsAppV2.Application.Common.Exceptions;

public class ApiException(
    string title,
    string message,
    Error[] errors,
    StatusCode statusCode) : Exception(message)
{
    public string Title => title;

    public Dictionary<string, object> Extensions => new() { ["errors"] = errors };

    public int StatusCode => (int)statusCode;

    public static ApiException NotFound(Error error, string message = "The requested resource was not found.")
        => new("Not Found", message, [error], Grpc.Core.StatusCode.NotFound);

    public static ApiException BadRequest(Error error, string message = "Invalid request parameters.")
        => new("Bad Request", message, [error], Grpc.Core.StatusCode.InvalidArgument);

    public static ApiException BadRequest(Error[] errors, string message = "Invalid request parameters.")
        => new("Bad Request", message, errors, Grpc.Core.StatusCode.InvalidArgument);

    public static ApiException Unauthorized(Error error, string message = "Authentication required.")
        => new("Unauthorized", message, [error], Grpc.Core.StatusCode.Unauthenticated);

    public static ApiException Forbidden(Error error, string message = "Insufficient permissions.")
        => new("Forbidden", message, [error], Grpc.Core.StatusCode.PermissionDenied);

    public static ApiException InternalServerError(Error[] errors, string message = "An unexpected error occurred.")
        => new("Internal Server Error", message, errors, Grpc.Core.StatusCode.Internal);
}