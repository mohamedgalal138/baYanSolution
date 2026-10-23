using baYan.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class ClientPhones : IPhoneNo
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string Number { get; set; } = string.Empty;



        public Client Client { get; set; } 
    }
}
