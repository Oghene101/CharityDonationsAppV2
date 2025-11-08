using System.Reflection;
using CharityDonationsApp.Infrastructure.Persistence.Comparators;
using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using CharityDonationsAppV2.Domain.Attributes;
using CharityDonationsAppV2.Domain.Entities;
using CharityDonationsAppV2.Infrastructure.Persistence.Configurations;
using CharityDonationsAppV2.Infrastructure.Persistence.Converters;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CharityDonationsAppV2.Infrastructure.Persistence.DbContexts;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Address> Addresses { get; set; }
    public DbSet<AuditTrail> AuditTrails { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<KycVerification> KycVerifications { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Wallet> Wallets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        var encryptionProvider = this.GetService<IEncryptionProvider>();
        modelBuilder.ApplyConfiguration(new KycVerificationConfiguration(encryptionProvider));

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType != typeof(string)) continue;

                var memberInfo = property.PropertyInfo ?? (MemberInfo)property.FieldInfo;
                if (memberInfo == null || !Attribute.IsDefined(memberInfo, typeof(EncryptedAttribute))) continue;

                property.SetValueConverter(new EncryptedConverter(encryptionProvider));
                property.SetValueComparer(new EncryptedConverterComparer());
            }
        }
    }
}