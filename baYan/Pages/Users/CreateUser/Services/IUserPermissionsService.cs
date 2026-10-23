using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Users.CreateUser.Services
{
    public interface IUserPermissionsService
    {
        List<RoleTemplateDto> GetRoleTemplates();
        List<ModulePermissionRowDto> GetModules();

    }
}
