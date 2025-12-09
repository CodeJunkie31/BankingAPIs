using BankingAPI.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingAPI.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        // For now we don't manage explicit transactions.
        // Later we can enhance this to coordinate multiple repository calls in one transaction.

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // We already execute commands immediately, so just return 0.
            return Task.FromResult(0);
        }
    }
}
