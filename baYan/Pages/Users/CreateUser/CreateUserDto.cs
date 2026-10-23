using System.ComponentModel.DataAnnotations;

namespace baYan.Pages.Users.CreateUser
{

    public sealed class ModuleGrantDto
    {
        public string ModuleId { get; set; } = default!;
        public List<string> PermissionKeys { get; set; } = new();
    }

    public class CUserDto
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "حقل الاسم مطلوب")]
        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "حقل المسمى الوظيفي مطلوب")]
        public string JobTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "حقل البريد الإلكتروني مطلوب")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "حقل كلمة المرور مطلوب")]
        public string Password { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public List<ModulePermissionRowDto> modules { get; set; } = new();
    }

    public class ModulePermissionRowDto
    {
        public string ModuleId { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Icon { get; set; } = "grid";
        public bool IsSensitive { get; set;}
        public bool IsEnabled { get; set; }
        public bool IsExpanded { get; set; }
        public Dictionary<string, bool> Permissions { get; } = new();
    }

    public sealed record PermissionDefinitionDto(string Key, string Name, bool IsSensitive);

    public sealed class RoleTemplateDto
    {
        public string Key { get; init; } = default!;
        public string Label { get; init; } = default!;
        public Dictionary<string, string[]> Modules { get; init; } = new();
    }


}
