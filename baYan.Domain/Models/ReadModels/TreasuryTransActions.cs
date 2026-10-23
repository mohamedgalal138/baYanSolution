using baYan.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models.ReadModels
{
    public class TreasuryTransActions
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int PayMethodId { get; set; }
        public int TreasuryId { get; set; }
        public double? Debit { get; set; }
        public double? Credit { get; set; }
        public int RaferanceNo { get; set; }
        public TreasuryTransactionType RaferanceType { get; set; }
        public string? Statment { get; set; }



        public Treasury Treasury { get; set; } 
        public PaymentMethod PaymentMethod { get; set; }

    }
}
