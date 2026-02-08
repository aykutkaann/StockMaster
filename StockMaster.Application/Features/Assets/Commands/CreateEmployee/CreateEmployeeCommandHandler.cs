using MediatR;
using StockMaster.Application.Interfaces;
using StockMaster.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.Features.Assets.Commands.CreateEmployee
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Guid>
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IGenericRepository<Employee> _genericRepository;

        public CreateEmployeeCommandHandler(IEmployeeRepository employeeRepository, IGenericRepository<Employee> genericRepository)
        {
            _employeeRepository = employeeRepository;
            _genericRepository = genericRepository;
        }

        public async Task<Guid> Handle(CreateEmployeeCommand request, CancellationToken cancellation)
        {
            Employee employee = new Employee
            {
                FullName = request.FullName,
                Email = request.Email,
                Department = request.Department
            };


            await _employeeRepository.AddAsync(employee);
            return employee.Id;
            

            
        }
    }
}
