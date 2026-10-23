using baYan.Components.Layout.Tabs;
using baYan.Pages.ExpenseCategory.AddCategory;
using baYan.IServices.ExpensesCategory;
using Microsoft.AspNetCore.Components;

namespace baYan.Pages.ExpenseCategory.CategoryIndex
{
    public class ExCategoryIndexBase : ComponentBase
    {
        [Inject] protected TabService _TabService { get; set; } = default!;

        [Inject] protected IExCategoryServices _ExCategoryServices { get; set; } = default!;

        protected List<ExCategoryIndexDto> _model { get; set; } = new();
        protected AddCategoryDto _EditModel { get; set; } = new();

        protected bool IsLoading { get; set; }
        protected bool IsFormOpen { get; set; } = false;


        protected override async Task OnInitializedAsync()
        {
            try
            {
                IsLoading = true;
                await LoadData();
            }
            finally
            {
                IsLoading = false;
            }
        }

        protected async Task LoadData()
        {
            _model = await _ExCategoryServices.GetAll();
        }

        protected async Task Save()
        {
            if(string.IsNullOrWhiteSpace(_EditModel.Name))
            {
                return;
            }

            var Message = await _ExCategoryServices.Create(_EditModel);

            IsFormOpen = false;

            await LoadData();

        }

        protected void OpenCreateForm()
        {
            IsFormOpen = true;
        }

        protected async Task Edit(int id)
        {
            _EditModel = await _ExCategoryServices.GetbyId(id);
            IsFormOpen = true;
        }

        public void CancelForm()
        {
            IsFormOpen = false;
            _EditModel = new();
        }

    }
}
