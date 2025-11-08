using CharityDonationsAppV2.Domain.Entities;

namespace CharityDonationsAppV2.Application.Common.Contracts.Abstractions.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetRefreshTokenAsync(string token);
}