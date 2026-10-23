using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class Inventory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }

        public List<InventoryProduct> Products { get; set; }
        public List<Purchase> Purchases { get; set; }
        public List<Invoice> Invoices { get; set; }
        public List<Pos> Pos { get; set; }
        public List<Refund> Refunds { get; set; }

        public List<TransferBetweenWarehouses> FromTransfers { get; set; }
        public List<TransferBetweenWarehouses> ToTransfers { get; set; }
    }
}
