using baYan.Domain.Enums;
using baYan.Domain.Models.ReadModels;



namespace baYan.Domain.Models
{
    public class Account
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public bool IsPostable { get; set; }
        public AccountsGategory? Gategory { get; set; }
        public AccountType AccountType { get; set; }
        public FinancialStatements FinancialStatements { get; set; }
        public bool IsMainAccount { get; set; }
        public bool IsSystemAccount { get; set; }
        public int Level { get; set; }


        public Account Parent { get; set; } 
        public List<Account>? Children { get; set; } 
        public List<JournalEntryDetails> JournalEntryDetails { get; set; } 
        public List<LedgerAccount> LedgerAccounts { get; set; } 
        public List<Client> Client { get; set; } 
        public List<Supplier> Supplier { get; set; } 
        public Expense Expense { get; set; } 
        public List<Treasury> Treasury { get; set; } 

    }
}
