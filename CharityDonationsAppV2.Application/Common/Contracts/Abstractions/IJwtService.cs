using System.Security.Claims;

namespace CharityDonationsAppV2.Application.Common.Contracts.Abstractions;

public interface IJwtService
{
    Task<Jwt_GenerateTokenResponse> GenerateToken(Jwt.GenerateTokenRequest request,
        CancellationToken cancellationToken = default);

    ClaimsPrincipal GetPrincipalFromExpiredToken(string accessToken);
}