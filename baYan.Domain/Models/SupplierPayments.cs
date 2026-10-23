using baYan.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class SupplierPayments : IBaseEntity
    {
        public int Id { get; set; }
        public string UserId { get ; set ; }
        public int BranchId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool isAudit { get; set; }
        public DateTime Date { get; set; }
        public int SupplierId { get; set; }
        public int? PurchaseId { get; set; }
        public double Amount { get; set; }
        public int TreasureId { get; set; }
        public int PayMethodId {  get; set; }
        public string? Comment { get; set; }
        public string? ImageUrl { get; set; }


        public AppUser AppUser { get; set; } 
        public Branch Branch { get; set; }
        public Supplier Supplier { get; set; } 
        public Treasury Treasury { get; set; } 
        public PaymentMethod PaymentMethod { get; set; } 
        public Purchase? Purchase { get; set; } 

    }
}
