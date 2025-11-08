using CharityDonationsAppV2.Application.Common.Exceptions;
using Grpc.Core;
using Grpc.Core.Interceptors;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CharityDonationsAppV2.Presentation.Middleware;

public class GrpcExceptionInterceptor(
    ILogger<GrpcExceptionInterceptor> logger) : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (ValidationException ex)
        {
            logger.LogWarning("Validation error: {Message}", ex.Message);
            throw new RpcException(new Status(StatusCode.InvalidArgument, ex.Message));
        }
        catch (ApiException ex)
        {
            logger.LogError(ex, "API error: {Message}", ex.Message);
            throw new RpcException(new Status((StatusCode)ex.StatusCode, ex.Message));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled server error");
            throw new RpcException(new Status(StatusCode.Internal, "An unexpected error occurred"));
        }
    }
}
