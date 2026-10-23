using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Client.ClientsIndex
{
    public class GetAllClientsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code {  get; set; } = string.Empty;
        public double Balance { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
