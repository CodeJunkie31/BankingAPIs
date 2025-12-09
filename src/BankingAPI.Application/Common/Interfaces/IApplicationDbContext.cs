using BankingAPI.Domain.Entities;
using System.Collections.Generic;

namespace BankingAPI.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        Task AddCustomerAsync(Customer customer, CancellationToken cancellationToken = default);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}


