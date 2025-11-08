using CharityDonationsAppV2.Application.Common.Contracts.Abstractions.Repositories;
using CharityDonationsAppV2.Domain.Entities;

namespace CharityDonationsAppV2.Application.Common.Contracts.Abstractions;

public interface IUnitOfWork
{
    public IRefreshTokenRepository RefreshTokensReadRepository { get; }
    public IRepository<RefreshToken> RefreshTokensWriteRepository { get; }
    public IKycVerificationRepository KycVerificationsReadRepository { get; }
    public IRepository<KycVerification> KycVerificationsWriteRepository { get; }
    public IAddressRepository AddressesReadRepository { get; }
    public IRepository<Address> AddressesWriteRepository { get; }
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}