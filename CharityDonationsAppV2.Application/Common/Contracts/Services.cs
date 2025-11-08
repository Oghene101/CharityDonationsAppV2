using User = CharityDonationsAppV2.Domain.Entities.User;

namespace CharityDonationsAppV2.Application.Common.Contracts;

public static class Jwt
{
    public record GenerateTokenRequest(User User, IList<string> Roles);
}

public static class Authentication
{
    public record CheckPasswordRequest(
        User User,
        string Password,
        int FailedLoginAttempts,
        string FailedLoginCacheKey);
}