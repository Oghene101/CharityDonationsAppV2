using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using CharityDonationsAppV2.Application.Common.Contracts.Abstractions.Repositories;
using CharityDonationsAppV2.Domain.Entities;
using Dapper;

namespace CharityDonationsAppV2.Infrastructure.Persistence.Repositories;

public class RefreshTokenRepository(
    IDbConnectionFactory connectionFactory) : IRefreshTokenRepository
{
    public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
    {
        using var connection = connectionFactory.CreateConnection();
        var sql = """
                  SELECT * FROM RefreshTokens 
                           WHERE Token = @token
                           AND IsRevoked = 0
                           AND IsUsed = 0
                           AND ExpiresAt > SWITCHOFFSET(SYSDATETIMEOFFSET(), '+00:00')
                  """;

        var result = await connection.QuerySingleOrDefaultAsync<RefreshToken>(sql, new { token });
        return result;
    }
}