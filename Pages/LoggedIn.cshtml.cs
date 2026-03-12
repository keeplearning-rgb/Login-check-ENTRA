using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EntraFederationDemo.Pages;

[Authorize]
public class LoggedInModel : PageModel
{
    public string IdTokenRaw { get; private set; } = "";
    public string JwtHeaderJson { get; private set; } = "";
    public string JwtPayloadJson { get; private set; } = "";
    public string ClaimsJson { get; private set; } = "";

    public async Task OnGet()
    {
        IdTokenRaw = await HttpContext.GetTokenAsync("id_token") ?? "(no id_token found)";

        if (IdTokenRaw.StartsWith("(no"))
            return;

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(IdTokenRaw);

        JwtHeaderJson = JsonSerializer.Serialize(jwt.Header, new JsonSerializerOptions { WriteIndented = true });
        JwtPayloadJson = JsonSerializer.Serialize(jwt.Payload, new JsonSerializerOptions { WriteIndented = true });

        var claims = jwt.Claims
            .GroupBy(c => c.Type)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Value).ToList());

        ClaimsJson = JsonSerializer.Serialize(claims, new JsonSerializerOptions { WriteIndented = true });
    }
}
