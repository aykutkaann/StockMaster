using StockMaster.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string FullName { get; set; }

        public string Email { get; set; }
        public string Department { get; set; }

        public virtual ICollection<AssetAssignment> Assignments { get; set; } = new List<AssetAssignment>();
    }
}
