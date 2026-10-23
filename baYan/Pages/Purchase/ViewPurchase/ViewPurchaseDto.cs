using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Purchase.ViewPurchase
{
    public class ViewPurchaseDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public double Total { get; set; }
        public double? Discount { get; set; }
        public double TotalOver =>((Total) - (Discount ?? 0));
        public double? PaidAmount { get; set; }
        public double? OutStanding =>((TotalOver )- (PaidAmount ?? 0));
        public string? Notes { get; set; } = string.Empty;
        public int TotalItems { get; set; }

        public List<InvoiceTypeDetailsViewDto> Details { get; set; } = new(); 
    }

}
