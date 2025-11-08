using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CharityDonationsAppV2.Infrastructure.Persistence.Converters;

internal class EncryptedConverter(
    IEncryptionProvider encryptionProvider) : ValueConverter<string, string>(
    v => encryptionProvider.Encrypt(v),
    v => encryptionProvider.Decrypt(v))
{
}