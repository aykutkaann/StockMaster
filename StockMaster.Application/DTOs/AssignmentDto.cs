using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.DTOs
{
    public class AssignmentDto
    {

        public string AssetName { get; set; }
        public string SerialNumber { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public DateTime AssignedDate { get; set; }
    }
}
