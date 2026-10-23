using baYan.IServices.Users;
using baYan.Pages.Users.CreateUser;
using baYan.Pages.Users.Login;
using baYan.Pages.Users.UsersIndex;
using baYan.ViewModel;
using System.Net.Http.Json;

namespace baYan.Services.Users
{
    public class UserServices(HttpClient httpClient , AuthenticationServices services , AppSession appSession) : IUserServices
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly AuthenticationServices _services = services;
        private readonly AppSession _appSession = appSession;
        public async Task<bool> CreateUser(CUserDto dto)
        {
            var Respones = await _httpClient.PostAsJsonAsync("Users/CreateUser", dto);
            if(!Respones.IsSuccessStatusCode)
                return false;


            return await Respones.Content.ReadFromJsonAsync<bool>();
        }

        public async Task<List<GetAllUsersDto>> GetAll()
        {
            var list = await _httpClient.GetFromJsonAsync<List<GetAllUsersDto>>("Users/GetAll");
            return list!;
        }

        public async Task<string> LogIn(LoginDto dto)
        {
            var Respones = await _httpClient.PostAsJsonAsync("Users/LogIn", dto);

            if (!Respones.IsSuccessStatusCode)
                return string.Empty ;
            return await Respones.Content.ReadAsStringAsync() ?? string.Empty;

        }

        public async Task Logout()
        {
            var Result = await _httpClient.PostAsync("Users/Logout" , null);
             _services.MarkUserAsLoggedOut();
        }
    }
}
