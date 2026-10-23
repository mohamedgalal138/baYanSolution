using baYan.Pages.Expenses.ExpensesIndex;
using baYan.IServices.Expenses;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.Expenses
{
    public class ExpensesServices(HttpClient httpClient) : IExpensesServices
    {
        protected HttpClient _HttpClient = httpClient;
        public async Task<PageResponse<ExpensesIndexDto>> GetAll(int? Id, DateTime? Date, int? TreasuryId, int? CategoryId)
        {
            var Response = await _HttpClient.GetFromJsonAsync<PageResponse<ExpensesIndexDto>>
                ($"Expenses/GetAll?Id={Id}&Date={Date}&TreasuryId={TreasuryId}&CategoryId={CategoryId}");

            return Response ?? new PageResponse<ExpensesIndexDto>();
        }
    }
}
