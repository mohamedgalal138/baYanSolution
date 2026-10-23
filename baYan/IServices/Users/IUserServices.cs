using baYan.Pages.Users.CreateUser;
using baYan.Pages.Users.Login;
using baYan.Pages.Users.UsersIndex;


namespace baYan.IServices.Users
{
    public interface IUserServices
    {
        Task<string> LogIn(LoginDto dto);
        Task Logout();
        Task<List<GetAllUsersDto>> GetAll();
        Task<bool> CreateUser(CUserDto dto);

    }
}
