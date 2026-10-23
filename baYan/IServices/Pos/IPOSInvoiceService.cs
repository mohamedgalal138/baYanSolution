using baYan.Pages.Pos.AddNew;
using baYan.Pages.Pos.PosIndex;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.Pos
{
    public interface IPOSInvoiceService
    {
        Task<int>Create(POSDto dto);
        Task<PageResponse<PosIndexDto>>GetAll
            (int? PosId , DateOnly? Date , int? ClientId , int? BranchId , int? TreasuryId , int? InventoryId);
    }
}
