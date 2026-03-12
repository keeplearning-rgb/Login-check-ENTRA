using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EntraFederationDemo.Pages;

public class LoginModel : PageModel
{
    [BindProperty]
    public string Email { get; set; } = "";

    public IActionResult OnPost()
    {
        var props = new AuthenticationProperties
        {
            RedirectUri = "/LoggedIn"
        };

        // Pass login_hint so Entra can pre-fill / route user (your federation happens after this)
        props.Items["login_hint"] = Email;

        return Challenge(props, OpenIdConnectDefaults.AuthenticationScheme);
    }
}
