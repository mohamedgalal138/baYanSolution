using baYan.Pages.Invoice.viewInvoices;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Purchase.AddPurchase
{
    public class PurchaseDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "12345678910";

        [Required(ErrorMessage ="يجب اختيار الفرع")]
        public LookUpDTO Branch {  get; set; }

        [Required(ErrorMessage = "يجب اختيار المخزن")]
        public LookUpDTO Inventory {  get; set; }

        [Range(1 , int.MaxValue , ErrorMessage ="يجب اختيار المورد")]
        public int SupplierId { get; set; }
        public string? SupplierName { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal TotalAmount => Products.Sum(e => e.Quantity * e.Price);
        public decimal? Discount { get; set; }
        public string? Notes { get; set; }

        [MinLength(1 , ErrorMessage ="يجب اختيار منتج واحد على الاقل")]
        public List<InvoiceProductViewModel> Products { get; set; } = new();
    }
}
