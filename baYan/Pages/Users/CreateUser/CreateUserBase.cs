using baYan.IServices.Users;
using baYan.Pages.Users.CreateUser.Services;
using baYan.Pages.Users.UsersIndex;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace baYan.Pages.Users.CreateUser
{
    public class CreateUserBase : ComponentBase
    {

        [Inject] private IUserPermissionsService Svc { get; set; } = default!;
        [Inject] protected IUserServices UserServices { get; set; } = default!;

        // ───────── ثوابت الصفحة ─────────
        protected static  readonly PermissionDefinitionDto[] PermDefs =
        {
            new("view",    "عرض",    false),
            new("create",  "إضافة",  false),
            new("edit",    "تعديل",  false),
            new("delete",  "حذف",    true),
            new("approve", "اعتماد", true),
            new("export",  "تصدير",  false),
        };

        protected static readonly string[] Departments =
        {
        "إدارة المبيعات", "إدارة المشتريات", "إدارة المخازن", "الإدارة المالية", "الموارد البشرية"
    };

        protected static readonly string[] Branches =
        {
        "الفرع الرئيسي — القاهرة", "فرع الإسكندرية", "فرع الجيزة"
    };

        protected static readonly Regex EmailRx =
            new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        // ───────── حالة الصفحة ─────────
        protected CUserDto _user = new();
        protected List<RoleTemplateDto> _roles = new();
        protected List<ModulePermissionRowDto> _modules = new();


        protected string? _appliedRoleKey;
        protected string _moduleSearch = string.Empty;

        protected string? _emailError;
        protected bool _saving;

        // توست
        protected string? _toastText;
        protected bool _toastError;
        protected int _toastSeq;
        protected bool IsLoading;
        // ───────── تهيئة ─────────
        protected override void OnInitialized()
        {
            try
            {
                // 1. جلب الأدوار والوحدات بأمان
                _roles = Svc.GetRoleTemplates() ?? new List<RoleTemplateDto>();
                _modules = Svc.GetModules() ?? new List<ModulePermissionRowDto>();
                _user.modules = _modules;

                // 2. ضمان تهيئة الـ Dictionary لكل وحدة لعدم حدوث KeyNotFoundException
                foreach (var m in _modules)
                {
                    if (m.Permissions == null) continue;

                    foreach (var d in PermDefs)
                    {
                        if (!m.Permissions.ContainsKey(d.Key))
                        {
                            m.Permissions[d.Key] = false;
                        }
                    }
                }

                // 3. تطبيق القالب الافتراضي إذا كانت القائمة غير فارغة
                if (_roles.Any())
                {
                    ApplyRole("sales");
                }
            }
            catch (Exception ex)
            {
                // يمكنك وضع Breakpoint هنا لمعرفة الخطأ الحقيقي
                System.Diagnostics.Debug.WriteLine($"Error in OnInitialized: {ex.Message}");
                throw;
            }
        }

        // ───────── خصائص العرض ─────────
        protected IEnumerable<ModulePermissionRowDto> VisibleModules =>
            string.IsNullOrWhiteSpace(_moduleSearch)
                ? _modules
                : _modules.Where(m =>
                    m.Name.Contains(_moduleSearch, StringComparison.OrdinalIgnoreCase) ||
                    m.Description.Contains(_moduleSearch, StringComparison.OrdinalIgnoreCase));

        protected static int EnabledCount(ModulePermissionRowDto m) =>
            m.Permissions.Values.Count(v => v);

        protected int EnabledModules => _modules.Count(m => m.IsEnabled);

        protected int TotalGrants => _modules.Sum(EnabledCount);

        protected string AppliedRoleLabel =>
            _roles.FirstOrDefault(r => r.Key == _appliedRoleKey)?.Label ?? "قالب مخصص";

        protected string SummaryText =>
            $"المحدَّد حالياً: {Ar(EnabledModules)} وحدات و{Ar(TotalGrants)} صلاحية — تُطبَّق فور حفظ المستخدم";

        /// <summary>أحرف الصورة الرمزية (أول حرفين من الاسم — بتتحدث مع الكتابة)</summary>
        protected string Initials
        {
            get
            {
                var parts = _user.FullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                return parts.Length switch
                {
                    0 => "؟",
                    1 => parts[0][..1],
                    _ => $"{parts[0][0]}{parts[1][0]}",
                };
            }
        }

        protected static string CounterText(ModulePermissionRowDto m) =>
           EnabledCount(m) > 0 ? $"{Ar(EnabledCount(m))} / {Ar(PermDefs.Length)}" : "—";

        /// <summary>تحويل الأرقام لأرقام عربية شرقية</summary>
        protected static string Ar(int value) =>
            string.Concat(value.ToString().Select(c => (char)('٠' + (c - '0'))));

        // ───────── قوالب الأدوار ─────────
        protected void ApplyRole(string key)
        {
            var role = _roles.FirstOrDefault(r => r.Key == key);
            if (role is null) return;

            _appliedRoleKey = key;

            foreach (var m in _modules)
            {
                var keys = role.Modules.TryGetValue(m.ModuleId, out var k) ? k
                         : role.Modules.TryGetValue("*", out var star) ? star
                         : Array.Empty<string>();

                var isAll = keys.Length == 1 && keys[0] == "all";

                m.IsEnabled = keys.Length > 0;
                m.IsExpanded = isAll || keys.Length >= 3;

                foreach (var d in PermDefs)
                    m.Permissions[d.Key] = isAll || keys.Contains(d.Key);
            }
        }

        // ───────── تفاعلات المصفوفة ─────────
        protected void ToggleExpand(ModulePermissionRowDto m) => m.IsExpanded = !m.IsExpanded;

        protected void OnModuleToggle(ChangeEventArgs e, ModulePermissionRowDto m)
        {
            var on = e.Value is bool b && b;
            m.IsEnabled = on;
            _appliedRoleKey = null;                      // بقى تعديل يدوي

            if (on)
            {
                m.Permissions["view"] = true;            // "عرض" أول صلاحية دايماً
                m.IsExpanded = true;
            }
            else
            {
                foreach (var d in PermDefs) m.Permissions[d.Key] = false;
                m.IsExpanded = false;
            }
        }

        protected void OnPermissionToggle(ChangeEventArgs e, ModulePermissionRowDto m, string key)
        {
            var on = e.Value is bool b && b;
            m.Permissions[key] = on;
            _appliedRoleKey = null;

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

        protected void SelectAll()
        {
            foreach (var m in _modules)
            {
                m.IsEnabled = true;
                m.IsExpanded = true;
                foreach (var d in PermDefs) m.Permissions[d.Key] = true;
            }
            _appliedRoleKey = null;
        }

        protected void ClearAll()
        {
            foreach (var m in _modules)
            {
                m.IsEnabled = false;
                m.IsExpanded = false;
                foreach (var d in PermDefs) m.Permissions[d.Key] = false;
            }
            _appliedRoleKey = null;
        }

        protected async Task SaveAsync()
        {

            
            var Result = await UserServices.CreateUser(_user);

            _emailError = string.IsNullOrWhiteSpace(_user.Email)
                ? "البريد الإلكتروني مطلوب"
                : !EmailRx.IsMatch(_user.Email) ? "صيغة البريد الإلكتروني غير صحيحة" : null;

            _saving = true;
            
        }

        private void ShowToast(string text, bool error = false)
        {
            _toastText = text;
            _toastError = error;
            _toastSeq++;
            StateHasChanged();

            var seq = _toastSeq;
            _ = HideToastLaterAsync(seq);
        }

        private async Task HideToastLaterAsync(int seq)
        {
            await Task.Delay(4500);
            if (_toastSeq != seq) return;                // فيه توست أحدث
            _toastText = null;
            await InvokeAsync(StateHasChanged);
        }

    }
}
