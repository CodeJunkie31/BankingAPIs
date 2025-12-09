// src/BankingAPI.Infrastructure/Repositories/CustomerRepository.cs
using System.Data;
using Microsoft.Data.SqlClient;
using BankingAPI.Application.Common.Interfaces;
using BankingAPI.Domain.Entities;

namespace BankingAPI.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public CustomerRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> CreateAsync(Customer customer, CancellationToken cancellationToken = default)
        {
            const string sql = @"
INSERT INTO Customers
(
    CustomerNumber,
    FirstName,
    LastName,
    Email,
    MobileNumber,
    DateOfBirth,
    IdNumber,
    CreatedAtUtc
)
OUTPUT INSERTED.Id
VALUES
(
    @CustomerNumber,
    @FirstName,
    @LastName,
    @Email,
    @MobileNumber,
    @DateOfBirth,
    @IdNumber,
    @CreatedAtUtc
);";

            // Strongly-typed SqlConnection
            await using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            // Strongly-typed SqlCommand
            await using SqlCommand command = connection.CreateCommand();
            command.CommandText = sql;
            command.CommandType = CommandType.Text;

            AddParameter(command, "@CustomerNumber", customer.CustomerNumber);
            AddParameter(command, "@FirstName", customer.FirstName);
            AddParameter(command, "@LastName", customer.LastName);
            AddParameter(command, "@Email", customer.Email);
            AddParameter(command, "@MobileNumber", customer.MobileNumber);
            AddParameter(command, "@DateOfBirth", customer.DateOfBirth);
            AddParameter(command, "@IdNumber", (object?)customer.IdNumber ?? DBNull.Value);
            AddParameter(command, "@CreatedAtUtc", customer.CreatedAtUtc);

            var result = await command.ExecuteScalarAsync(cancellationToken);
            return Convert.ToInt32(result);
        }

        private static void AddParameter(SqlCommand command, string name, object value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }
    }
}
