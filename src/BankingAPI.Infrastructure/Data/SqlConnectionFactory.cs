// src/BankingAPI.Infrastructure/Data/SqlConnectionFactory.cs
using Microsoft.Data.SqlClient;
using BankingAPI.Application.Common.Interfaces;

namespace BankingAPI.Infrastructure.Data
{
    public class SqlConnectionFactory : ISqlConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}



