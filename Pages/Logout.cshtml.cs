using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EntraFederationDemo.Pages;

public class LogoutModel : PageModel
{
    public IActionResult OnPost()
    {
        // This triggers:
        // 1) local cookie sign-out
        // 2) redirect to Entra end_session_endpoint (OIDC logout)
        // 3) redirect back to PostLogoutRedirectUri
        var props = new AuthenticationProperties
        {
            RedirectUri = "/"
        };

        return SignOut(props,
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme);
    }
}
