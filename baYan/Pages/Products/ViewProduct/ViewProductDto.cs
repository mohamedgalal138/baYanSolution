using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Products.ViewProduct
{
    public class ViewProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int? StockQuantity { get; set; }

        public List<InventoryBalane> InventoryBalanes { get; set; } = new();

        public List<ProductLogDto> ProductsLogs { get; set; } = new(); 

    }

    public class ProductLogDto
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
