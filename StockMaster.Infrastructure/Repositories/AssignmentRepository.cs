using Microsoft.EntityFrameworkCore;
using StockMaster.Application.Interfaces;
using StockMaster.Domain.Entities;
using StockMaster.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Infrastructure.Repositories
{
    public class AssignmentRepository: GenericRepository<AssetAssignment>, IAssignmentRepository
    {
        private readonly StockMasterDbContext _context;

        public AssignmentRepository(StockMasterDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<AssetAssignment>> GetAssignmentWithDetailsAsync()
        {
            return await _context.AssetAssignments
                .Include(x => x.Asset)
                .Include(x => x.Employee)
                .ToListAsync();
        }
    }
}
