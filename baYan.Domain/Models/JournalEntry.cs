using baYan.Domain.Interfaces;
using baYan.Domain.Models.ReadModels;


namespace baYan.Domain.Models
{
    public class JournalEntry : IBaseEntity
    {
        public int Id { get; set; }
        public string UserId { get ; set ; }
        public int BranchId { get; set; }
        public bool isAudit { get ; set ; }
        public DateTime Date { get; set; }
        public bool bySystem { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;

        public AppUser AppUser { get; set; } 
        public Branch Branch { get; set; }
        public List<JournalEntryDetails> Details { get; set; } 
        public List<LedgerAccount> LedgerAccounts { get; set; } 

    }
}
