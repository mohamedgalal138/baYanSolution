using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.DTO
{
    public class Profile
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code {  get; set; } = string.Empty;
        public int InvoiceCount { get; set; }
        public int PaymentCount { get; set; }
        public int RefundCount { get; set; }
        public double? InvoiceAmount { get; set; }
        public double? PaymentAmount { get; set; }
        public double? RefundAmount { get; set; }
        public double OutStanding { get; set; }
    }
}
