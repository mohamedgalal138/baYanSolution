using baYan.Pages.Inventory.TransferbetweenInv;
using baYan.Pages.Inventory.TransferbWarehouseIndex;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.TransferbWarehouse
{
    public interface ITransferbetweenWarehouseServices
    {
        Task<int>Create(TransferbtweenInvDto dto);
        Task<PageResponse<TransferbWarehouseIndexDto>> GetAll(int? Id, DateTime? Date, int? FromInv, int? ToInv, int? BranchId);
    }
}
