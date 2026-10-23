using baYan.Components.Layout.Tabs;
using baYan.IServices.Users;
using baYan.Services;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;


namespace baYan.Pages.Users.Login
{
    public class LoginBase : ComponentBase 
    {
        [Inject] protected IUserServices UserServices { get; set; } = default!;
        [Inject] protected TabService TabService { get; set; } = default!;
        [Inject] private NavigationManager Nav { get; set; } = default!;
        [Inject] private AppSession AppSession { get; set; } = default!;

        [Inject] protected AuthenticationServices AuthenticationServices { get; set; } = default!;


        public LoginDto _form = new();
        protected string? _error;
        protected string? _toast;
        protected bool _busy;
        protected bool _showPass;
        protected bool _errUser;
        protected bool _errPass;

        protected async Task HandleLogin()
        {
            _errUser = string.IsNullOrWhiteSpace(_form.UserName);
            _errPass = string.IsNullOrWhiteSpace(_form.Password);
            _error = null;

            if (_errUser || _errPass) return;

            _busy = true;
            StateHasChanged();

            try
            {

                var UserName = await UserServices.LogIn(_form);

                if (!string.IsNullOrEmpty(UserName))
                {
                    AppSession.UserName = UserName;

                    AuthenticationServices.MarkUserAsAuthenticated(UserName);
                    Nav.NavigateTo("/");
                   // TabService.OpenTab("الرئيسية", typeof(Home));
                }
                else
                {
                    _error = "اسم المستخدم أو كلمة المرور غير صحيحة.";
                    StateHasChanged();
                }
            }
            finally
            {
                _busy = false;
            }
        }

        protected void ForgotPassword()
        {
            _toast = "تواصل مع مدير النظام لإعادة تعيين كلمة المرور.";
            StateHasChanged();
            _ = Task.Run(async () =>
            {
                await Task.Delay(3500);
                _toast = null;
                await InvokeAsync(StateHasChanged);
            });
        }



    }
}
