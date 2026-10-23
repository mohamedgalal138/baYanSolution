using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class PosDetails
    {
        public int Id { get; set; }
        public int PosId { get; set; }
        public int ProductId { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public double? Discount { get; set; }


        public Pos Pos { get; set; }
    }
}
