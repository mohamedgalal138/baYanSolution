using baYan.Components.Layout.Tabs;
using baYan.IServices.Users;
using baYan.Pages.Users.CreateUser;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace baYan.Pages.Users.UsersIndex
{
    public class UserIndexBase : ComponentBase
    {
        [Inject] protected IUserServices UserServices { get; set; } = default!;
        [Inject] protected TabService TabService { get; set; } = default!;

        protected List<GetAllUsersDto> Users { get; set; } = new();

        protected bool IsLoading;
        protected override async Task OnInitializedAsync()
        {
            try
            {
                IsLoading = true;
                Users = await UserServices.GetAll();

            } catch (Exception ex) 
            {

            }
            finally
            {
                IsLoading = false;
            }

        }
        protected void AddUser()
        {
            TabService.OpenTab("اضافه مستخدم", typeof(CreateUserView));
        }

    }
}
