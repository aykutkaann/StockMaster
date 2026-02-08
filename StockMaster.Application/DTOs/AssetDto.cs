using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.DTOs
{
    public class AssetDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string SerialNumber { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
    }
}
