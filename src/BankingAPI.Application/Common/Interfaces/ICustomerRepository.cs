using BankingAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingAPI.Application.Common.Interfaces
{
    public interface ICustomerRepository
    {
        Task<int> CreateAsync(Customer customer, CancellationToken cancellationToken = default);
        // later: GetByIdAsync, GetPagedAsync, etc.
    }
}
