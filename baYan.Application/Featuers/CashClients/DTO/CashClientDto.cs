using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.CashClients.DTO
{
    public class CashClientDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Phone { get; set; } 
    }
}
