using CharityDonationsAppV2.Application.Common.Contracts;
using CharityDonationsAppV2.Application.Common.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using User = CharityDonationsAppV2.Domain.Entities.User;

namespace CharityDonationsAppV2.Application.Features.Auth.Commands;

public static class ResetPassword
{
    public record Command(string Email, string Token, string NewPassword) : IRequest<Result<string>>;

    public class Handler(
        UserManager<User> userManager) : IRequestHandler<Command, Result<string>>
    {
        public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user == null)
                throw ApiException.NotFound(new Error
                    { Code = "Auth.Error", Message = $"User with email '{request.Email}' not found" });

            var result = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
            if (!result.Succeeded)
                throw ApiException.BadRequest(result.Errors
                    .Select(e => new Error { Code = e.Code, Message = e.Description })
                    .ToArray());

            return Result.Success("Your new password has been set.");
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Email must be a valid email address");

            RuleFor(x => x.Token)
                .NotEmpty().WithMessage("Authentication required");
        }
    }
}