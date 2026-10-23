
using System.ComponentModel.DataAnnotations.Schema;

namespace baYan.Domain.Models
{
    public class InvoiceDetails
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public int ProductId { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

        
        public Product Product { get; set; } 
        public Invoice Invoice { get; set; }  

    }
}
