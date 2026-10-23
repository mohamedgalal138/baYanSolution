using baYan.Pages.Users.UsersIndex;

namespace baYan.ViewModel
{
    public class AppSession
    {
        public int CurrentPosTemplateId { get; set; } = 2;
        public string UserName { get; set; } = string.Empty;

        public  GetAllUsersDto? CurrentUser { get; set; }

        public  List<string> Permissions { get; set; } = new List<string>();

        public  LookUpDTO? CurrentBranch { get; set; }

        public  LookUpDTO? CurrentInventory { get; set; }     

        public  bool HasPermission(string permission) => Permissions.Contains(permission);


    }
}
