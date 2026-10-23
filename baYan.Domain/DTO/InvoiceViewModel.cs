using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace baYan.Domain.DTO
{
    public class InvoiceViewModel
    {
        public int InvoiceId { get; set; }

        public int ClientId { get; set; }

        public string? ClientName { get; set; }

        public DateTime Date { get; set; }

        public double Total { get; set; }

        public double TotalOver  => Total - (Discount ?? 0) + (Transfer ?? 0);

        public double? Discount { get; set; } 
       
        public double? Transfer { get; set; } 

        public double? Outstanding => TotalOver -( PaidAmount ?? 0) - (RefundAmount ?? 0);

        public int? TotalQuantity => Products.Sum(p => p.Quantity);

        public double? PaidAmount { get; set; }
        
        public double? RefundAmount { get; set; }


        public List<InvoiceProductViewModel> Products { get; set; } = new List<InvoiceProductViewModel>();

    }


    public class InvoiceProductViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string? ProductName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
}
