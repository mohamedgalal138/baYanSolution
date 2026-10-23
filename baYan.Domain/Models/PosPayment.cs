using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class PosPayment
    {
        public int Id { get; set; }
        public int PosId { get; set; }
        public double Amount {  get; set; }
        public int PayMethodId { get; set; }
        public string? Comment { get; set; }
        public int TreasuryId { get; set; }

        public Pos Pos {  get; set; }
        public PaymentMethod PayMethod { get; set; }
        public Treasury Treasury { get; set; }

    }
}
