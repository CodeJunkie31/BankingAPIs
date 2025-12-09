using BankingAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingAPI.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string CustomerNumber { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string MobileNumber { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public string? IdNumber { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
    }
