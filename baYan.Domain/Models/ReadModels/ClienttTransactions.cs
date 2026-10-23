using baYan.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.NetworkInformation;

namespace baYan.Domain.Models.ReadModels
{

    public class ClienttTransactions
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int ClientId { get; set; }
        public double? Debit { get; set; }
        public double? Credit { get; set; }
        public int RaferanceNo { get; set; }
        public AccountTransactionType RaferanceType { get; set; }
        public string? Statment { get; set; }


        public Client Client { get; set; } 

    }

}

