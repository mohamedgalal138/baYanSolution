using baYan.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace baYan.Domain.Models.ReadModels
{
    public class ProductsLog
    {
        public int Id { get; set; } 
        public int ProductId { get; set; }
        public int QuantityChanged { get; set; }
        public DateTime Date { get; set; }
        public ProductActions Action { get; set; }
        public int RaferanceNo { get; set; }
        public int InventoryId { get; set; }


        public Product Product { get; set; } 
        public Inventory Inventory { get; set; }



    }
}
