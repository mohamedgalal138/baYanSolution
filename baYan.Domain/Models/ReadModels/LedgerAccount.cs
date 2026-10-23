
namespace baYan.Domain.Models.ReadModels
{
    public class LedgerAccount
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public DateTime Date { get; set; }
        public int AccountId { get; set; }
        public int JounralEntryId { get; set; }
        public string Statment { get; set; } = string.Empty;
        public double? Credit { get; set; }
        public double? Debit { get; set; }



        public Account Account { get; set; } 
        public JournalEntry JounralEntry { get; set; } 
        public Branch Branch { get; set; }
    }
}
