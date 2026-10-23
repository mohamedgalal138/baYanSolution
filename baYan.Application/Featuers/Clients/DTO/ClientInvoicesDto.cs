using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.DTO
{
    public class ClientInvoicesDto
    {
        public int Id { get; set; }
        public DateTime Date {  get; set; }
        public double Total {  get; set; }
        public double OutStanding {  get; set; }
    }
}
