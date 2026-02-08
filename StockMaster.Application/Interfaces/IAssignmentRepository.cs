using StockMaster.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.Interfaces
{
    public interface IAssignmentRepository : IGenericRepository<AssetAssignment>
    {
        Task<List<AssetAssignment>> GetAssignmentWithDetailsAsync();
    }
}
