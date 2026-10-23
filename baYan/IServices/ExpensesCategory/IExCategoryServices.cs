using baYan.Pages.ExpenseCategory.AddCategory;
using baYan.Pages.ExpenseCategory.CategoryIndex;
using baYan.Pages.Expenses.AddExpenses;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.ExpensesCategory
{
    public interface IExCategoryServices
    {
        Task<List<ExCategoryIndexDto>> GetAll();
        Task<List<LookUpDTO>> GetExCategoryLookup();
        Task<AddCategoryDto> GetbyId(int id);
        Task<string> Create(AddCategoryDto dto);
    }
}
