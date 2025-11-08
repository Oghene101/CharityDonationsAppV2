using CharityDonationsAppV2.Domain.Entities;

namespace CharityDonationsAppV2.Application.Common.Contracts.Abstractions.Repositories;

public interface IKycVerificationRepository
{
    Task<KycVerification?> GetKycVerificationAsync(Guid userId);
    Task<KycVerification?> GetKycVerificationWithAddressesAsync(Guid userId);
}