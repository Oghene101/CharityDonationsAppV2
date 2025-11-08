using CharityDonationsAppV2.Domain.Entities;

namespace CharityDonationsAppV2.Application.Common.Contracts.Abstractions.Repositories;

public interface IAddressRepository
{
    Task<IEnumerable<Address>> GetAddressesAsync(Guid kycVerificationId);

    Task<bool> AddressExistsAsync(Guid kycVerificationId, string houseNumber,
        string street, string city, string state, string country);
}