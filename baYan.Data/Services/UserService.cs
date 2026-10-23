using baYan.Domain.Models;
using baYan.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;
using baYan.Application.Featuers.Users.DTO;

namespace baYan.Data.Services
{
    public class UserService(SignInManager<AppUser> manager , UserManager<AppUser> user , ICacheService cache) : IUserServices
    {
        private readonly SignInManager<AppUser> _manager = manager;
        private readonly ICacheService _cache = cache;
        private readonly UserManager<AppUser> _userManager = user;


        public Task<string> CreateUser(CreateUserDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<AppUser> EditUserAsync(string UserId)
        {
            throw new NotImplementedException();
        }

        public async Task<( bool, string)> LoginAsync(LoginDto dto)
        {
            var Result = await _manager.PasswordSignInAsync(dto.UserName,dto.Password, false, false);

            if (Result.Succeeded)
            {
                    var User = await _manager.UserManager.FindByEmailAsync(dto.UserName);
                
                    var Roles = await _userManager.GetRolesAsync(User);
                    //_cache.Set<string>($"UserRoles_{User.Id}", string.Join(",", Roles), DateTimeOffset.UtcNow.AddHours(1));
                    //_cache.Set<string>(User.Id , User.FirstName, DateTimeOffset.UtcNow.AddHours(1));
                    return (true , User.FullName);
               
            }

            return (false, "");

        }

        public async Task LogOutAsync()
        {
            await _manager.SignOutAsync();
        }


    }
}
