using baYan.Pages.Invoice.viewInvoices;
using baYan.ViewModel;
using System.ComponentModel.DataAnnotations;


namespace baYan.Pages.Invoice.AddInvoices
{
    public class AddInvoiceDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "12345678910";

        [Required(ErrorMessage = "يجب اختيار الفرع")]
        public LookUpDTO Branch { get; set; }

        [Required(ErrorMessage = "يجب اختيار المخزن")]
        public LookUpDTO Inventory { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "يجب اختيار العميل")]
        public int ClientId { get; set; }
        public string? ClientName { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal TotalAmount => Products.Sum(e => e.Quantity * e.Price);
        public decimal? Discount { get; set; }
        public decimal? Transfer { get; set; }
        public string? Notes { get; set; }

        [MinLength(1, ErrorMessage = "يجب اختيار منتج واحد على الاقل")]
        public List<InvoiceProductViewModel> Products { get; set; } = new();

    }
   
}
