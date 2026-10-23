using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class TransferBetweenWarehouses
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string UserId { get; set; }
        public int BranchId {  get; set; }
        public int FromWarhouseId { get; set; }
        public int ToWarhouseId { get; set; }
        public bool IsAccepted { get; set; }
        

        public List<TransferBetweenWarehousesDetails> Details { get; set; }
        public AppUser User { get; set; }
        public Branch Branch {  get; set; }
        public Inventory FromInventory { get; set; }
        public Inventory ToInventory { get; set; }
    }
}
