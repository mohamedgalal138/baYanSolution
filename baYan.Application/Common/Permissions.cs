using baYan.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Common
{
    public static class Permissions
    {
        public static List<string> GeneratePermissionsForModule(SystemModules module)
        {
            return new List<string>
            {
                $"Permissions.{module}.View",
                $"Permissions.{module}.Create",
                $"Permissions.{module}.Edit",
                $"Permissions.{module}.Delete"
            };
        }

        public static List<string> GetAllPermissions()
        {
            var allPermissions = new List<string>();

            foreach (SystemModules module in Enum.GetValues(typeof(SystemModules)))
                allPermissions.AddRange(GeneratePermissionsForModule(module));
            
            return allPermissions;
        }

    }
}
