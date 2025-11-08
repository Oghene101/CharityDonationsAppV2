using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using CharityDonationsAppV2.Application.Extensions;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using static CharityDonationsAppV2.AuthService;

namespace CharityDonationsAppV2.Presentation.Services;

public class AuthService(
    ISender sender,
    ILogger<AuthService> logger) : AuthServiceBase, IGrpcServiceMarker
{
    [AllowAnonymous]
    public override async Task<ApiResponseWithData> SignUp(SignUpRequest request, ServerCallContext context)
    {
        var command = request.ToCommand();
        var result = await sender.Send(command);
        var apiResponse = new ApiResponseWithData
        {
            IsSuccess = true,
            Message = "Completed successfully",
            StatusCode = (int)StatusCode.OK,
            Data = Any.Pack(new GuidValue { Value = result.ToString() })
        };

        return apiResponse;
    }

    public override Task<ApiResponse> ConfirmEmail(ConfirmEmailRequest request, ServerCallContext context)
    {
        return base.ConfirmEmail(request, context);
    }

    [AllowAnonymous]
    public override async Task<ApiResponseWithData> SignIn(SignInRequest request, ServerCallContext context)
    {
        var command = request.ToCommand();
        SignInResponse result = await sender.Send(command);
        var apiResponse = new ApiResponseWithData
        {
            IsSuccess = true,
            Message = "Completed successfully",
            StatusCode = (int)StatusCode.OK,
            Data = Any.Pack(result)
        };

        return apiResponse;
    }

    [AllowAnonymous]
    public override async Task<ApiResponseWithData> RefreshToken(RefreshTokenRequest request, ServerCallContext context)
    {
        var command = request.ToCommand();
        Jwt_GenerateTokenResponse result = await sender.Send(command);
        var apiResponse = new ApiResponseWithData
        {
            IsSuccess = true,
            Message = "Completed successfully",
            StatusCode = (int)StatusCode.OK,
            Data = Any.Pack(result)
        };

        return apiResponse;
    }

    public override async Task<ApiResponse> ChangePassword(ChangePasswordRequest request, ServerCallContext context)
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

    [AllowAnonymous]
    public override async Task<ApiResponse> ForgotPassword(ForgotPasswordRequest request, ServerCallContext context)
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

    [AllowAnonymous]
    public override async Task<ApiResponse> ResetPassword(ResetPasswordRequest request, ServerCallContext context)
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