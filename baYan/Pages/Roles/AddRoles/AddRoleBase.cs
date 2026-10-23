using baYan.Components.Layout.Tabs;
using baYan.Pages.Users.CreateUser;
using baYan.Pages.Users.CreateUser.Services;
using Microsoft.AspNetCore.Components;


namespace baYan.Pages.Roles.AddRoles
{
    public class AddRoleBase : ComponentBase
    {
        [Inject] private IUserPermissionsService PermissionsService { get; set; } = default!;  
        [Inject] protected TabService TabService { get; set; } = default!;

        protected static readonly PermissionDefinitionDto[] Perm =
        {
            new("view",    "عرض",    false),
            new("create",  "إضافة",  false),
            new("edit",    "تعديل",  false),
            new("delete",  "حذف",    true),
            new("approve", "اعتماد", true),
            new("export",  "تصدير",  false),
        };

        protected AddRolesDto RolesDto { get; set; } = new();

        protected List<ModulePermissionRowDto> Modules { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            await Task.CompletedTask;

            Modules = PermissionsService.GetModules();
            foreach (var m in Modules)
                foreach (var d in Perm)
                    m.Permissions[d.Key] = false;


        }

        protected void ToggleExpand(ModulePermissionRowDto m) => m.IsExpanded = !m.IsExpanded;

        protected void OnModuleToggle(ChangeEventArgs e, ModulePermissionRowDto m)
        {
            var on = e.Value is bool b && b;
            m.IsEnabled = on;

            if (on)
            {
                m.Permissions["view"] = true;            // "عرض" أول صلاحية دايماً
                m.IsExpanded = true;
            }
            else
            {
                foreach (var d in Perm) m.Permissions[d.Key] = false;
                m.IsExpanded = false;
            }
        }

        protected void OnPermissionToggle(ChangeEventArgs e, ModulePermissionRowDto m, string key)
        {
            var on = e.Value is bool b && b;
            m.Permissions[key] = on;

            if (on && !m.IsEnabled)
            {
                m.IsEnabled = true;
                m.IsExpanded = true;
            }
            else if (!on && m.Permissions.Values.All(v => v == false))
            {
                m.IsEnabled = false;                     // آخر صلاحية اتشالت
            }
        }

        protected async Task SaveAsync()
        {
            await Task.CompletedTask;
        }
    }
}
