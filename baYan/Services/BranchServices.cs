using baYan.IServices.Branchs;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services
{
    public class BranchServices(HttpClient httpClient) : IBranchServices
    {
        private readonly HttpClient _httpClient = httpClient;
        public async Task<List<LookUpDTO>> BranchsLookUp()
        {
            var list = await _httpClient.GetFromJsonAsync<List<LookUpDTO>>("Branchs/LookUp");
            return list ?? new List<LookUpDTO>();

        }
    }
}
