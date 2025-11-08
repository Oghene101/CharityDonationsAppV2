using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using CharityDonationsAppV2.Application.Extensions;
using Grpc.Core;
using MediatR;
using static CharityDonationsAppV2.AdminService;

namespace CharityDonationsAppV2.Presentation.Services;

public class AdminService(
    ISender sender,
    ILogger<AdminService> logger) : AdminServiceBase, IGrpcServiceMarker
{
    public override async Task<ApiResponse> SendEmailConfirmation(SendEmailConfirmationRequest request, ServerCallContext context)
    {
        var command = request.ToCommand();
        var result = await sender.Send(command);
        var apiResponse = new ApiResponse
        {
            IsSuccess = true,
            Message = result,
            StatusCode = (int)StatusCode.OK,
        };
        
        return apiResponse;
    }

    public override async Task<ApiResponse> FastForwardLockOutEnd(FastForwardLockOutEndRequest request, ServerCallContext context)
    {
        var command = request.ToCommand();
        var result = await sender.Send(command);
        var apiResponse = new ApiResponse
        {
            IsSuccess = true,
            Message = result,
            StatusCode = (int)StatusCode.OK,
        };
        
        return apiResponse;
    }
}