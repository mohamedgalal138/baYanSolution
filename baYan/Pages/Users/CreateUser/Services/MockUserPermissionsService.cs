using baYan.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Users.CreateUser.Services
{
    public class MockUserPermissionsService : IUserPermissionsService
    {
        private static readonly string[] AllPerms = { "view", "create", "edit", "delete", "approve", "export" };

        public List<RoleTemplateDto> GetRoleTemplates() => new()
        {
            new() { Key = "admin", Label = "مدير النظام",  Modules = new() { ["*"] = AllPerms } },

            new() 
            { Key = "accountant", Label = "محاسب",

                    Modules = new()
                    {
                        ["fin"]   = new[]{ "view", "create", "edit", "approve", "export" },
                        ["sales"] = new[]{ "view", "export" },
                        ["purch"] = new[]{ "view", "export" },
                        ["inv"]   = new[]{ "view" },
                        ["rep"]   = new[]{ "view", "export" },
                        ["set"]   = new[]{ "view" },
                    } 
            },

            new() 
            { Key = "sales", Label = "موظف مبيعات",
                    Modules = new()
                    {
                        ["sales"] = new[]{ "view", "create", "edit", "export" },
                        ["purch"] = new[]{ "view"},
                        ["inv"]   = new[]{ "view"},
                        ["rep"]   = new[]{ "view", "export" },
                    } 
            },

            new() 
            { Key = "store", Label = "أمين مخزن",
                    Modules = new()
                    {
                        ["inv"]   = new[]{ "view", "create", "edit", "export" },
                        ["purch"] = new[]{ "view", "create" },
                        ["sales"] = new[]{ "view" },
                        ["rep"]   = new[]{ "view" },
                    } 
            },

            new() 
            { Key = "viewer", Label = "مشاهد فقط",
                    Modules = new()
                    {
                        ["sales"] = new[]{ "view" }, ["purch"] = new[]{ "view" }, ["inv"] = new[]{ "view" },
                        ["fin"]   = new[]{ "view" }, ["hr"]    = new[]{ "view" }, ["rep"] = new[]{ "view" },
                    }
            },
        };

        public List<ModulePermissionRowDto> GetModules() => new()
        {      
              new() { ModuleId = "Pos", Name = SystemModules.نقاط_البيع.ToString(), Icon = "cart",
                    Description = "فواتير البيع، عروض الأسعار، العملاء"},

              new() { ModuleId = "sales", Name = SystemModules.المبيعات.ToString(), Icon = "cart",
                    Description = "فواتير البيع، عروض الأسعار، العملاء" },

              new() { ModuleId = "Clients", Name = SystemModules.العملاء.ToString(), Icon = "cart",
                    Description = "فواتير البيع، عروض الأسعار، العملاء" },


              new() { ModuleId = "Suppliers", Name = SystemModules.الموردين.ToString(), Icon = "cart",
                    Description = "فواتير البيع، عروض الأسعار، العملاء" },

              new() { ModuleId = "purch", Name = SystemModules.المشتريات.ToString(), Icon = "truck",
                    Description = "أوامر الشراء، الموردون، المرتجعات" },

              new() { ModuleId = "Products", Name = SystemModules.المنتجات.ToString(), Icon = "cart",
                    Description = "فواتير البيع، عروض الأسعار، العملاء" },

              new() { ModuleId = "inv",   Name = SystemModules.المخازن.ToString(), Icon = "box",
                    Description = "الأصناف، الجرد، التحويلات بين المخازن" },

              new() { ModuleId = "Expenses", Name = SystemModules.المصاريف.ToString(), Icon = "cart",
                    Description = "فواتير البيع، عروض الأسعار، العملاء" },

              new() { ModuleId = "Branches", Name = SystemModules.الفروع.ToString(), Icon = "cart",
                    Description = "فواتير البيع، عروض الأسعار، العملاء" },

              new() { ModuleId = "fin",   Name = SystemModules.الحسابات.ToString(), Icon = "calc",
                    Description = "القيود اليومية، الميزانية، الضرائب" },

              new() { ModuleId = "rep",   Name = SystemModules.التقارير.ToString(), Icon = "chart",
                    Description = "لوحات المؤشرات، تقارير الأداء، التصدير" },

              new() { ModuleId = "set",   Name = SystemModules.الاعدادات.ToString(), Icon = "gear", IsSensitive = true,
                    Description = "المستخدمون، الصلاحيات، بيانات الشركة" },
        };


    }
}
