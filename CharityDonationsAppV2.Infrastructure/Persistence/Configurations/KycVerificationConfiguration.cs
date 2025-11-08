using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using CharityDonationsAppV2.Domain.Entities;
using CharityDonationsAppV2.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CharityDonationsAppV2.Infrastructure.Persistence.Configurations;

public class KycVerificationConfiguration(
    IEncryptionProvider encryptionProvider) : IEntityTypeConfiguration<KycVerification>
{
    public void Configure(EntityTypeBuilder<KycVerification> builder)
    {
        builder.HasIndex(k => k.UserId).IsUnique();
        builder.HasIndex(k => k.BvnHash).IsUnique();
        builder.HasIndex(k => k.NinHash).IsUnique();
        builder.Property(k => k.BvnCipher).HasConversion(new EncryptedConverter(encryptionProvider));
        builder.Property(k => k.NinCipher).HasConversion(new EncryptedConverter(encryptionProvider));
    }
}