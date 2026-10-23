using baYan.Pages.ExpenseCategory.AddCategory;
using baYan.Pages.ExpenseCategory.CategoryIndex;
using baYan.Pages.Expenses.AddExpenses;
using baYan.IServices.ExpensesCategory;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.ExCategory
{
    public class ExCategoryServices(HttpClient httpClient) : IExCategoryServices
    {
        protected HttpClient _HttpClient = httpClient;

        public async Task<string> Create(AddCategoryDto dto)
        {
            var Response = await _HttpClient.PostAsJsonAsync("ExpensesCategories/Create", dto);

            if (Response.IsSuccessStatusCode)
                return "تم الاضافه بنجاح";
            else
                return "حدث خطا";

        }

        public async Task<List<ExCategoryIndexDto>> GetAll()
        {
            var model = await _HttpClient.GetFromJsonAsync<List<ExCategoryIndexDto>>("ExpensesCategories/GetAll");
            return model ?? new List<ExCategoryIndexDto>();
        }

        public async Task<AddCategoryDto> GetbyId(int id)
        {
            var model = await _HttpClient.GetFromJsonAsync<AddCategoryDto>($"ExpensesCategories/GetbyId/{id}");
            return model ?? new AddCategoryDto();
        }

        public async Task<List<LookUpDTO>> GetExCategoryLookup()
        {
            var lookup = await _HttpClient.GetFromJsonAsync<List<LookUpDTO>>("ExpensesCategories/LookUp");
            return lookup ?? new List<LookUpDTO>();
        }


    }
}
