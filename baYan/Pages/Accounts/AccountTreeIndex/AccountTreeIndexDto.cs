using baYan.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Accounts.AccountTreeIndex
{
    public class AccountTreeIndexDto
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public bool IsPostable { get; set; }
        public AccountsGategory? Gategory { get; set; }
        public AccountType AccountType { get; set; }
        public FinancialStatements FinancialStatements { get; set; }
        public bool IsMainAccount { get; set; }
        public bool IsSystemAccount { get; set; }
        public int Level { get; set; }
        public List<AccountTreeIndexDto> Children { get; set;}

    }
}
