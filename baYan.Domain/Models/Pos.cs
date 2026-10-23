using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class Pos
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateOnly Date {  get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public TimeOnly Time { get; set; } = TimeOnly.FromDateTime(DateTime.Now);
        public string UserId { get; set; }
        public int BranchId { get; set; }
        public int InventoryId { get; set; }
        public double? Discount { get; set; }
        public double? Transfer {  get; set; }
        public double Total { get; set; }
        public string? Comment { get; set; }

        public List<PosDetails> Details {  get; set; }
        public List<PosPayment> Payments { get; set; }
        public AppUser User { get; set; }
        public Branch Branch { get; set; }
        public Inventory Inventory { get; set; }
        public CashClient CashClient { get; set; }


    }
}
