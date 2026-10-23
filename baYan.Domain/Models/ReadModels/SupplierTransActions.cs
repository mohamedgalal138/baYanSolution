using baYan.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models.ReadModels
{
    public class SupplierTransActions
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int SupplierId { get; set; }
        public double? Debit { get; set; }
        public double? Credit { get; set; }
        public int RaferanceNo { get; set; }
        public AccountTransactionType RaferanceType { get; set; }
        public string? Statment { get; set; }



        public Supplier Supplier { get; set; }
    }
}
