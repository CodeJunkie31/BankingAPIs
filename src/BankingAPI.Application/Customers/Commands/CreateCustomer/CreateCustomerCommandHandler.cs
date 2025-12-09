using AutoMapper;
using BankingAPI.Application.Common.Interfaces;
using BankingAPI.Application.Customers.Dtos;
using BankingAPI.Domain.Entities;
using MediatR;

namespace BankingAPI.Application.Customers.Commands.CreateCustomer
{
    public class CreateCustomerCommandHandler
        : IRequestHandler<CreateCustomerCommand, CustomerDto>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateCustomerCommandHandler(
            ICustomerRepository customerRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CustomerDto> Handle(
            CreateCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var customer = new Customer
            {
                CustomerNumber = GenerateCustomerNumber(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                MobileNumber = request.MobileNumber,
                DateOfBirth = request.DateOfBirth,
                IdNumber = request.IdNumber
            };

            var newId = await _customerRepository.CreateAsync(customer, cancellationToken);
            customer.Id = newId;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<CustomerDto>(customer);
        }

        private string GenerateCustomerNumber()
        {
            return $"CUST-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}";
        }
    }
}
