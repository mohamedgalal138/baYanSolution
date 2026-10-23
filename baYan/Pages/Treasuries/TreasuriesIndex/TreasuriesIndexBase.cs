using baYan.Components.Layout.Tabs;
using baYan.Pages.JournalEntries.AddJournalEntry;
using baYan.Pages.Treasuries.AddTreasuries;
using baYan.IServices.Treasuries;
using Microsoft.AspNetCore.Components;


namespace baYan.Pages.Treasuries.TreasuriesIndex
{
    public class TreasuriesIndexBase : ComponentBase
    {

        [Inject] protected TabService _TabService { get; set; } = default!;
        [Inject] protected ITreasuriesServices _TreasuriesServices { get; set; } = default!;
        protected List<TreasuriesIndexDto> Model { get; set; } = new();
        protected AddTreasuryDto _AddModel { get; set; } = new();

        protected TreasuryDetailsDto? Details { get; set; } = new();

        protected TreasuryDetails DetailsView { get; set; } = new TreasuryDetails();
        protected AccountLookupDto? _Account { get; set; } = new(); 
        protected bool IsLoading {  get; set; }
        protected bool IsFormOpen { get; set; }

        protected bool OpenDetails { get; set; }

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
            Model = await _TreasuriesServices.GetAll();
        }

        protected async Task GetDetails(int Id , string Name , decimal Balance)
        {
            Details = await _TreasuriesServices.GetDetails(Id);

            DetailsView._Details = Details;
            DetailsView.Name = Name;
            DetailsView.Balance = Balance;


            
            OpenDetails = true;
        }

        protected async Task Edit(int Id)
        {
            var EditModel = await _TreasuriesServices.GetbyId(Id);
            if (EditModel.Succes)
            {
                _AddModel = EditModel.dto;
     
                OpenForm();
                StateHasChanged();
            }
            else
            {
              await Application.Current.MainPage.DisplayAlert("خطا", "حدث خطا ما..", "موافق");
            }
        }

        protected void OpenForm()
        {
            IsFormOpen = true;

        }

        protected void CloseForm()
        {
            IsFormOpen = false;
            _AddModel = new AddTreasuryDto();
        }

        protected async Task SaveForm()
        {
            IsLoading = true;
            var respons = await _TreasuriesServices.Create(_AddModel);

            if (!respons)
            {
               await  Application.Current.MainPage.DisplayAlert("خطا", "حدث خطا ما" , "موافق");
                IsLoading = false;
            }
            else
            {
                IsLoading = false;
                CloseForm();
                await LoadData();
            }
        }

    }
}
