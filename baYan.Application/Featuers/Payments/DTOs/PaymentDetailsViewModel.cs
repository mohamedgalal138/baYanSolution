using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Payments.DTOs
{
    public class PaymentDetailsViewModel
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateTime Date {  get; set; }
        public double Amount { get; set; }
        public string PayMethod { get; set; } = string.Empty;
        public string Treasury { get; set; } = string.Empty;
        public string? Comment { get; set; }
    }
}
