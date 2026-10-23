using baYan.Pages.JournalEntries.AddJournalEntry;
using baYan.IServices.AccountsTree;
using baYan.IServices.Expenses;
using baYan.IServices.ExpensesCategory;
using baYan.IServices.Treasuries;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Expenses.AddExpenses
{
    public class AddExpenseBase : ComponentBase
    {
        [Inject] protected IExpensesServices _ExpensesServices { get; set; } = default!;
        [Inject] protected ITreasuriesServices  _TreasuriesServices { get; set; } = default!;
        [Inject] protected IExCategoryServices _ExCategoryServices { get; set; } = default!;
        [Inject] protected IAccountsTreeServices _AccountsServices { get; set; } = default!;


        protected List<LookUpDTO> Treasuries { get; set; } = new();
        protected List<LookUpDTO> Category {  get; set; } = new();

        [Parameter] public int Id { get; set; }

        protected AddExpenseDto _model { get; set; } = new();
        public AccountLookupDto? SelectedAccount { get; set; } = new();

        protected bool Isloading { get; set; }

        protected string? ImagePreviewUrl { get; set; }



        protected override async Task OnInitializedAsync()
        {
            try
            {
                Isloading = true;

                Category = await _ExCategoryServices.GetExCategoryLookup();
                Treasuries = await _TreasuriesServices.GetTreasriesLookUp();

                if (Id != 0)
                {

                }
                else
                {
                    _model = new AddExpenseDto();

                }
            }
            finally
            {
                Isloading = false;
            }
        }

        protected async Task HandleFileSelected(InputFileChangeEventArgs e)
        {
            var file = e.File;
            if (file != null)
            {
                // معالجة الصور فقط للمعاينة
                if (file.ContentType.StartsWith("image/"))
                {
                    var resizedImage = await file.RequestImageFileAsync(file.ContentType, 600, 600);
                    var buffer = new byte[resizedImage.Size];
                    await resizedImage.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024).ReadAsync(buffer);

                    ImagePreviewUrl = $"data:{file.ContentType};base64,{Convert.ToBase64String(buffer)}";
                }

                // يمكنك هنا حفظ الملف كـ byte[] داخل الـ _model أو إرساله للسيرفيس
                // _model.AttachmentFile = file; 
            }
        }

        protected void OnAccountSelected(AccountLookupDto? selected)
        {
            SelectedAccount = selected;
            _model.AccountId = selected?.Id ?? 0; 
        }

        protected async Task<IEnumerable<AccountLookupDto>> SearchAccounts(string value , CancellationToken cancellationToken = default)
        {

            if (string.IsNullOrWhiteSpace(value))
                return Enumerable.Empty<AccountLookupDto>();

            var result = await _AccountsServices.GetAccountsLookup(value, cancellationToken);
            return result ?? new List<AccountLookupDto>();

        }

        protected async Task SaveExpense()
        {
            await Task.CompletedTask;
        }

    }
}
