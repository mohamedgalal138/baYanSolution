using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Roles.AddRoles
{
    public class AddRolesDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public List<RolePermissions> RolePermissions { get; set; } = new();
    }

    public record RolePermissions(string RoleId , string PermissionType , bool Value);
}
