// src/BankingAPI.Application/Common/Interfaces/ISqlConnectionFactory.cs
using Microsoft.Data.SqlClient;

namespace BankingAPI.Application.Common.Interfaces
{
    public interface ISqlConnectionFactory
    {
        SqlConnection CreateConnection();
    }
}
