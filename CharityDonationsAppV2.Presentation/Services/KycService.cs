using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using CharityDonationsAppV2.Application.Extensions;
using Grpc.Core;
using MediatR;
using static CharityDonationsAppV2.KycService;

namespace CharityDonationsAppV2.Presentation.Services;

public class KycService(
    ISender sender,
    ILogger<KycService> logger) : KycServiceBase, IGrpcServiceMarker
{
    public override async Task<ApiResponse> AddBvn(AddBvnRequest request, ServerCallContext context)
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

    public override async Task<ApiResponse> AddNin(AddNinRequest request, ServerCallContext context)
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

    public override async Task<ApiResponse> AddAddress(AddAddressRequest request, ServerCallContext context)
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