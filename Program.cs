using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var oidc = builder.Configuration.GetSection("OpenIdConnectSettings");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        options.Cookie.Name = "entra-demo-auth";
    })
    .AddOpenIdConnect(options =>
    {
        options.Authority = oidc["Authority"];
        options.ClientId = oidc["ClientId"];
        options.ClientSecret = oidc["ClientSecret"];

        options.ResponseType = OpenIdConnectResponseType.Code;
        options.CallbackPath = oidc["CallbackPath"] ?? "/signin-oidc";

        options.SaveTokens = true;                 // so we can fetch id_token after login
        options.GetClaimsFromUserInfoEndpoint = false;
        options.MapInboundClaims = false;

        options.SignedOutCallbackPath = oidc["SignedOutCallbackPath"] ?? "/signout-callback-oidc";

        // OIDC sign-out: include id_token_hint + post_logout_redirect_uri
        options.Events = new OpenIdConnectEvents
        {
            OnRedirectToIdentityProvider = context =>
            {
                // If we set a login_hint on our /Login page, forward it to Entra
                if (context.Properties.Items.TryGetValue("login_hint", out var hint) && !string.IsNullOrWhiteSpace(hint))
                {
                    context.ProtocolMessage.LoginHint = hint;
                }
                return Task.CompletedTask;
            },
            OnRedirectToIdentityProviderForSignOut = async context =>
            {
                // Add id_token_hint (recommended by RP-initiated logout spec)
                var idToken = await context.HttpContext.GetTokenAsync("id_token");
                if (!string.IsNullOrWhiteSpace(idToken))
                {
                    context.ProtocolMessage.IdTokenHint = idToken;
                }

                var postLogout = oidc["PostLogoutRedirectUri"];
                if (!string.IsNullOrWhiteSpace(postLogout))
                {
                    context.ProtocolMessage.PostLogoutRedirectUri = postLogout;
                }
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
