using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Purchase.IndexPurchase
{
    public class PurchaseIndexDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;   
        public DateTime Date { get; set; }
        public DateTime CreatedAt { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string InventoryName { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public decimal NetTotal { get; set; }

    }
}
