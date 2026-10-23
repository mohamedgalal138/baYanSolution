using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Purchases.DTOs
{
    public class PurchaseDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public DateTime CreatedAt { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string InventoryName { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public decimal? Discount { get; set; }
        public decimal NetTotal => Total - (Discount ?? 0);

    }
}
