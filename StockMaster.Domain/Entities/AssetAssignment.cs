using StockMaster.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Domain.Entities
{
    public class AssetAssignment : BaseEntity
    {
        public Guid AssetId { get; set; }
        public Guid EmployeeId { get; set; }


        public DateTime AssignedDate { get; set; }
        public DateTime? ReturnDate { get; set; }


        public virtual Asset Asset { get; set; }
        public virtual Employee Employee { get; set; }


    }
}
