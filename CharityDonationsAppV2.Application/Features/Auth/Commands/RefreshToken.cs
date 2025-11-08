using System.Security.Claims;
using CharityDonationsAppV2.Application.Common.Contracts;
using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using CharityDonationsAppV2.Application.Common.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using User = CharityDonationsAppV2.Domain.Entities.User;

namespace CharityDonationsAppV2.Application.Features.Auth.Commands;

public static class RefreshToken
{
    public record Command(string AccessToken, string RefreshToken) : IRequest<Result<Jwt_GenerateTokenResponse>>;

    public class Handler(
        IJwtService jwt,
        UserManager<User> userManager,
        IUnitOfWork uOw) : IRequestHandler<Command, Result<Jwt_GenerateTokenResponse>>
    {
        public async Task<Result<Jwt_GenerateTokenResponse>> Handle(Command request,
            CancellationToken cancellationToken)
        {
            var principal = jwt.GetPrincipalFromExpiredToken(request.AccessToken);
            var email = principal.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
                throw new InvalidOperationException("JWT missing 'email' claim.");

            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
                throw ApiException.Unauthorized(new Error { Code = "Auth.Error", Message = "Invalid token" });

            var refreshToken = await uOw.RefreshTokensReadRepository.GetRefreshTokenAsync(request.RefreshToken);
            if (refreshToken is null || refreshToken.UserId != user.Id)
                throw ApiException.Unauthorized(new Error { Code = "Auth.Error", Message = "Invalid token" });

            var roles = await userManager.GetRolesAsync(user);
            var token = await jwt.GenerateToken(new Jwt.GenerateTokenRequest(user, roles), cancellationToken);

            // todo: update refresh token auditables and mark as used & revoked
            return Result.Success(token);
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.AccessToken)
                .NotEmpty().WithMessage("Access token is required");

            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("Refresh token required")
                .MaximumLength(44).WithMessage("Refresh token is invalid");
        }
    }
}