using baYan.Components.Layout.Tabs;
using baYan.IServices.AccountsTree;
using baYan.IServices.JournalEntries;
using Microsoft.AspNetCore.Components;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.JournalEntries.AddJournalEntry
{
    public class AddJournalBase : ComponentBase
    {
        [Inject] protected IJournalEntryServices _journalEntryServices { get; set; } = default!;
        [Inject] protected IAccountsTreeServices _accountsTreeServices { get; set; } = default!;
        [Inject] protected TabService _TabServices { get; set; } = default!;


        [Parameter] public int? Id { get; set; }

        protected AddJournalEntryDto _model = new();

        protected AccountLookupDto? _selectedCreditAccount;

        protected AccountLookupDto? _selectedDebitAccount;

        protected bool IsEdit => Id.HasValue && Id.Value != 0;

        protected string CreditTitle => _model.CreditAccounts.Count > 1 ? "من مذكورين" : "من حـ/";
        protected string DebitTitle => _model.DebitAccounts.Count > 1 ? "إلى مذكورين" : "إلى حـ/";

        protected decimal TotalCredit => _model.CreditAccounts.Sum(x => x.Amount);
        protected decimal TotalDebit => _model.DebitAccounts.Sum(x => x.Amount);
        protected bool IsBalanced => TotalCredit == TotalDebit && TotalCredit >= 0;

        protected override async Task OnInitializedAsync()
        {
                AddCreditRow();
                AddDebitRow();

            await Task.CompletedTask;
        }

        protected void OnSelectedCreditAccount(AccountLookupDto? selected)
        {
            if(selected != null)
            {
                _selectedCreditAccount = selected;
            }
            else
            {
                _selectedCreditAccount = null;
            }

        }

        protected void OnSelectedDebitAccount(AccountLookupDto? selected)
        {
            if (selected != null)
            {
                _selectedDebitAccount = selected;
            }
            else
            {
                _selectedDebitAccount = null;
            }

        }

        protected async Task<IEnumerable<AccountLookupDto>> SearchAccounts(string value, CancellationToken token)
        {
            if(string.IsNullOrEmpty(value))
                return Enumerable.Empty<AccountLookupDto>();


            var list = await _accountsTreeServices.GetAccountsLookup(value, token);
            return list;
        }

        protected void AddCreditRow() => _model.CreditAccounts.Add(new JournalEntryRowDto());
        protected void RemoveCreditRow(JournalEntryRowDto row) => _model.CreditAccounts.Remove(row);

        protected void AddDebitRow() => _model.DebitAccounts.Add(new JournalEntryRowDto());
        protected void RemoveDebitRow(JournalEntryRowDto row) => _model.DebitAccounts.Remove(row);

        protected async Task SaveEntry()
        {
            await _journalEntryServices.Create(_model);
            _TabServices.CloseTab(_TabServices.ActiveTab.Id);
        }

    }
}
