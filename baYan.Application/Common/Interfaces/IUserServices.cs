using baYan.Application.Featuers.Users.DTO;
using baYan.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Common.Interfaces
{
    public interface IUserServices
    {
        Task<(bool , string)> LoginAsync(LoginDto dto);
        Task LogOutAsync();
        Task<AppUser> EditUserAsync(string UserId);
        Task<string> CreateUser(CreateUserDto dto);

    }
}
