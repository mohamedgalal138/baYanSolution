using baYan.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Dto
{
    public class SupplierIndexDto
    {
        public int Id {  get; set; }
        public string Name { get; set; } = string.Empty;
        public double Balance { get; set; }

    }
}
