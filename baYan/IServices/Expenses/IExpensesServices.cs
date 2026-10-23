using baYan.Pages.Expenses.ExpensesIndex;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.Expenses
{
    public interface IExpensesServices
    {
        Task<PageResponse<ExpensesIndexDto>> GetAll(int? Id , DateTime? Date , int? TreasuryId , int? CategoryId);
    }
}
