using StockMaster.Domain.Common;
using StockMaster.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Domain.Entities
{
    public class Asset : BaseEntity
    {
        public string Name { get; set; }
        public string SerialNumber { get; set; }
        public decimal Price { get; set; }
        public AssetStatus  Status   { get; set; }


        public virtual ICollection<AssetAssignment> Assignments { get; set; }
            = new List<AssetAssignment>();
    }
}
