using baYan.Pages.Treasuries.AddTreasuries;
using baYan.Pages.Treasuries.TreasuriesIndex;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.Treasuries
{
    public interface ITreasuriesServices
    {
        Task<List<LookUpDTO>> GetTreasriesLookUp();
        Task<List<TreasuriesIndexDto>> GetAll();
        Task<bool> Create(AddTreasuryDto dto);
        Task<(bool Succes , AddTreasuryDto? dto)> GetbyId(int  id);
        Task<TreasuryDetailsDto?> GetDetails(int Id);

    }
}
