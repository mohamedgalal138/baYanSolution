using baYan.Domain.Enums;
using baYan.Domain.Models.ReadModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace baYan.Domain.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; 
        public string Code { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int AccountNo { get; set; }
        public double Balance {  get; set; }
        public double? Creditlimit { get; set; }
        public bool IsActive { get; set; }


        public Account Account { get; set; } 
        public List<Invoice> Invoices { get; set; } 
        public List<ClienttTransactions> ClientTransactionss { get; set; } 
        public List<Payment> payments { get; set; } 
        public List<Refund> Refunds { get; set; } 
        public List<ClientPhones> Phones { get; set; } 



    }
}
