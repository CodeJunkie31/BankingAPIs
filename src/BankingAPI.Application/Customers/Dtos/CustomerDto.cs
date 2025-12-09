using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingAPI.Application.Customers.Dtos
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string CustomerNumber { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string MobileNumber { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
    }
}
