using baYan.IServices.PayMethod;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.PayMethod.PayMethodIndex
{
    public class PayMethodBase : ComponentBase
    {
        [Inject] protected IPayMethodServices _PayMethodServices { get; set; } = default!;

        protected List<PayMethodDto> PayModel { get; set; } = new();
        protected PayMethodDto AddModel { get; set; } = new();

        protected bool IsLoading { get; set; } = false;
        protected bool IsFormOpen { get; set; } = false;

        protected override async Task OnInitializedAsync()
        {

            await LoadPayMethod();
        }

        protected async Task LoadPayMethod()
        {
             PayModel = await _PayMethodServices.GetAll();
        }

        protected async Task Save()
        {
            await _PayMethodServices.Create(AddModel);

            IsFormOpen = false;

            await LoadPayMethod();
        }

        protected void OpenCreateForm()
        {
            AddModel = new (); // تصفير الموديل
            IsFormOpen = true;
        }

        protected async Task OpenEditForm( int Id)
        {
            AddModel = await _PayMethodServices.GetById(Id);
            IsFormOpen = true;
        }

        protected void CloseForm()
        {
            IsFormOpen = false;
        }

        protected async Task ChangeState(int Id)
        {
            await _PayMethodServices.UpdateState(Id);

            await LoadPayMethod();
        }



    }
}
