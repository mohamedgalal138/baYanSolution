using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasuries.DTO
{
    public class AddTreasuryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public AccountLookUp? SelectedAccount {  get; set; }

    }

    public class AccountLookUp
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code {  get; set; } = string.Empty;
    }
}
