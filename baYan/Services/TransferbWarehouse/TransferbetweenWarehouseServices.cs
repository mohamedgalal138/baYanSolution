using baYan.IServices.TransferbWarehouse;
using baYan.Pages.Inventory.TransferbetweenInv;
using baYan.Pages.Inventory.TransferbWarehouseIndex;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.TransferbWarehouse
{
    public class TransferbetweenWarehouseServices(HttpClient httpClient) : ITransferbetweenWarehouseServices
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<int> Create(TransferbtweenInvDto dto)
        {
            var Result = await _httpClient.PostAsJsonAsync<TransferbtweenInvDto>("TransferBetweenInventories/Create", dto);

            if (!Result.IsSuccessStatusCode) return 0;

            return await Result.Content.ReadFromJsonAsync<int>();

            
        }

        public async Task<PageResponse<TransferbWarehouseIndexDto>> GetAll(int? Id, DateTime? Date, int? FromInv, int? ToInv, int? BranchId)
        {
            var model = await _httpClient.GetFromJsonAsync<PageResponse<TransferbWarehouseIndexDto>>
                ($"TransferBetweenInventories/Index?Id={Id}&Date={Date}&FromInv={FromInv}&ToInv={ToInv}&BranchId={BranchId}");

            return model ?? new PageResponse<TransferbWarehouseIndexDto>();
        }
    }
}
