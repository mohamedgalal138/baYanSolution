using baYan.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.DTO
{
    public class GetAllClientsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code {  get; set; } = string.Empty;
        public double Balance { get; set; }
        public string Status => Balance >= 0 ? "مدين" : "دائن";
    }
}
