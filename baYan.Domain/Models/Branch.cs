using baYan.Domain.Models.ReadModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class Branch
    {
        public int Id {  get; set; }
        public string Name { get; set; } = string.Empty;
        public string NormlizedName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;


        public List<Invoice> Invoices { get; set; }
        public List<Refund> Refunds { get; set; }
        public List<Purchase> Purchases { get; set; }
        public List<RefundPurchase> RefundPurchases {  get; set; }
        public List<Payment> ClientsPayments { get; set; }
        public List<SupplierPayments> SuppliersPayments { get; set; }
        public List<JournalEntry> JournalEntries { get; set; }
        public List<LedgerAccount> LedgerAccounts { get; set; }
        public List<Expense> Expenses { get; set; }
        public List<TransferBetweenWarehouses> TransferBetweenWarehouses { get; set; }
        public List<Pos> Pos {  get; set; }


    }
}
