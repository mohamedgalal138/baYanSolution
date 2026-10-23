using baYan.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace baYan.Domain.Models
{
    public class Expense : IBaseEntity
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int BranchId { get; set; }
        public int AccountId { get; set; }
        public DateTime Date { get; set; }
        public double Amount { get; set; }
        public string? Comment { get; set; }
        public int ExpenseCategoryId { get; set; }
        public int TreasuryId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool isAudit { get ; set;}
        public string? ImageUrl { get; set; }




        public Account Account { get; set; } 
        public Branch Branch { get; set; }
        public AppUser AppUser { get; set; } 
        public ExpenseCategory category { get; set; } 
        public Treasury Treasury { get; set; } 
    }
}
