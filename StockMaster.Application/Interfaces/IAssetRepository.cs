using System;
using System.Collections.Generic;
using System.Text;
using StockMaster.Domain.Entities;

namespace StockMaster.Application.Interfaces
{
    public interface IAssetRepository : IGenericRepository<Asset>
    {
    }
}
