using System.Data;
using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using Microsoft.Data.SqlClient;

namespace CharityDonationsAppV2.Infrastructure.Persistence;

public class SqlConnectionFactory(
    string connectionString) : IDbConnectionFactory
{
    public IDbConnection CreateConnection() => new SqlConnection(connectionString);
}