using baYan.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Expenses.DTO
{
    public class ExpensesDto
    {
        public int Id {  get; set; }
        public DateTime Date {  get; set; }
        public double Amount { get; set; }
        public int CategoryId { get; set; }
        public int TreasuryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string TreasuryName { get; set; } = string.Empty;
        public string? Description { get; set; }

    }
}
