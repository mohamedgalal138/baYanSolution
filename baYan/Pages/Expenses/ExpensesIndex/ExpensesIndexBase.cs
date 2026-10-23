using baYan.Components.Layout.Tabs;
using baYan.IServices.Expenses;
using baYan.IServices.ExpensesCategory;
using baYan.IServices.Treasuries;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Expenses.ExpensesIndex
{
    public class ExpensesIndexBase : ComponentBase
    {
        [Inject] protected IExpensesServices _ExpensesServices { get; set; } = default!;
        [Inject] protected ITreasuriesServices  _TreasuriesServices  { get; set; } = default!;
        [Inject] protected IExCategoryServices  _ExCategoryServices { get; set; } = default!;

        [Inject] protected TabService _TabService { get; set; } = default!;

        protected List<LookUpDTO> Treasury { get; set; } = new();
        protected List<LookUpDTO> ExCategory { get; set; } = new();

        protected PageResponse<ExpensesIndexDto> _Response { get; set; } = new();

        protected bool Isloading { get; set; }
        protected int? Id { get; set; }
        protected DateTime? Date {  get; set; }
        protected int? TreasuryId {  get; set; }
        protected int? CategoryId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                Isloading = true;
                await GetExpenses();
                Treasury = await _TreasuriesServices.GetTreasriesLookUp();
                ExCategory = await _ExCategoryServices.GetExCategoryLookup();

            }
            finally
            {
                Isloading = false;
            }

        }

        protected async Task GetExpenses()
        {
            _Response = await _ExpensesServices.GetAll(Id , Date , TreasuryId , CategoryId);
        }

    }
}
