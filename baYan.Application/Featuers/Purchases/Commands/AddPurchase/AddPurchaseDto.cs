using baYan.Domain.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Purchases.Commands.AddPurchase
{
    public class AddPurchaseDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public LookUpDTO Branch { get; set; }
        public LookUpDTO Inventory { get; set; }
        public int SupplierId { get; set; }
        public string? SupplierName { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public decimal? Discount { get; set; }
        public string? Notes { get; set; }

        public List<InvoiceProductViewModel> Products { get; set; } = new(); 
    }

    public class InvoiceProductViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
