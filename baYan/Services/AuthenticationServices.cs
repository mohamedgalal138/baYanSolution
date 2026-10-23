using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace baYan.Services
{
    public class AuthenticationServices : AuthenticationStateProvider
    {
        private  ClaimsPrincipal _anonymous = new ClaimsPrincipal(new ClaimsIdentity());

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {

            return Task.FromResult(new AuthenticationState(_anonymous));
        }

        public void MarkUserAsAuthenticated(string username)
        {
            var claims = new List<Claim>
            {
              new(ClaimTypes.Name, username)
            };


            var identity = new ClaimsIdentity(
                 claims,
                 authenticationType: "CustomAuth"
            );

            Preferences.Set("auth_username", username);


            _anonymous = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
        }

        public void MarkUserAsLoggedOut()
        {
            _anonymous = new ClaimsPrincipal(new ClaimsIdentity());
            Preferences.Remove("auth_username");

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
        }
    }
}