using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class SupplierPhones
    {

        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;


        public Supplier Supplier { get; set; } 
    }
}
