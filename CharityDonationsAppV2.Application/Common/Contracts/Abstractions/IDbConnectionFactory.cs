using System.Data;

namespace CharityDonationsAppV2.Application.Common.Contracts.Abstractions;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}