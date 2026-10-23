using baYan.IServices.CashClients;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.CashClients
{
    public class CashClientServices(HttpClient httpClient) : ICashClientServices
    {
        private readonly HttpClient _httpClient = httpClient;
        public async Task<List<CashClientLookUpDTO>> GetCashClientbySearch(string str, CancellationToken cancellationToken)
        {
            var list = await _httpClient.GetFromJsonAsync<List<CashClientLookUpDTO>>
                ($"CashClient/Search?str={str}", cancellationToken);
            return list ?? new List<CashClientLookUpDTO>();
        }
    }
}
