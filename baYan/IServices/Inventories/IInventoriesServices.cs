using baYan.Pages.Inventory.InventoryIndex;
using baYan.ViewModel;


namespace baYan.IServices.Inventories
{
    public interface IInventoriesServices
    {
        Task<List<InventoriesIndexDto>> GetAll();
        Task<(bool isSuccess, string message)> Create(InventoriesIndexDto dto);
        Task<InventoriesIndexDto?>GetbyId(int id);
        Task<List<LookUpDTO>> GetAllLookups();
    }
}
