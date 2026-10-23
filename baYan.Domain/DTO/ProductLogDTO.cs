using baYan.Domain.Models.ReadModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.DTO
{
    public class ProductLogDTO
    {
        public int ProductId { get; set; }
        public string code { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int? StockQuantity { get; set; }

        public List<InventoryBalane> InventoryBalanes { get; set; }

        public List<ProductLog> ProductsLogs { get; set; }
    }
    public class ProductLog
    {
        public int QuantityChanged { get; set; }
        public DateTime Date { get; set; }
        public string Action { get; set; } = string.Empty;
        public int RaferanceNo { get; set; }
        public string InventoryName { get; set; } = string.Empty;

    }

    public class InventoryBalane
    {
        public int ProductBalance { get; set; }
        public string InventoryName { get; set; } = string.Empty;
    }
}
