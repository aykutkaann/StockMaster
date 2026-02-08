using StockMaster.Application.Interfaces;
using StockMaster.Domain.Entities;
using StockMaster.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Infrastructure.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee> , IEmployeeRepository
    {

        public EmployeeRepository(StockMasterDbContext dbContext) : base(dbContext)
        {

        }
    }
}
