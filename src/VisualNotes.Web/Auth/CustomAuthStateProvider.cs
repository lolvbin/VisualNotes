using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using VisualNotes.Web.Services; // Importa nosso serviço nativo

namespace VisualNotes.Web.Auth;

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly LocalStorageService _localStorage; // Usando nossa classe nativa
    private readonly HttpClient _http;

    public CustomAuthStateProvider(LocalStorageService localStorage, HttpClient http)
    {
        _localStorage = localStorage;
        _http = http;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("authToken");

        if (string.IsNullOrWhiteSpace(token))
        {
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt")));
    }

    public async Task MarkUserAsAuthenticated(string token)
    {
        await _localStorage.SetItemAsync("authToken", token);

        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var authenticatedUser = new ClaimsPrincipal(new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt"));
        var authState = Task.FromResult(new AuthenticationState(authenticatedUser));
        NotifyAuthenticationStateChanged(authState);
    }

    public async Task MarkUserAsLoggedOut()
    {
        await _localStorage.RemoveItemAsync("authToken");
        _http.DefaultRequestHeaders.Authorization = null;
        var anonymousUser = new ClaimsPrincipal(new ClaimsIdentity());
        var authState = Task.FromResult(new AuthenticationState(anonymousUser));
        NotifyAuthenticationStateChanged(authState);
    }

    private static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
    var claims = new List<Claim>();
    var parts = jwt.Split('.');
    if (parts.Length < 2) return claims;

    var payload = parts[1];
    var jsonBytes = ParseBase64WithoutPadding(payload);
    var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

    if (keyValuePairs != null)
    {
        foreach (var kvp in keyValuePairs)
        {
            var key = kvp.Key;
            var value = kvp.Value?.ToString() ?? string.Empty;

            // Mapeia variações de chave de "Nome" para o ClaimTypes.Name do C#
            if (key == "name" || key == "unique_name" || key == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")
            {
                claims.Add(new Claim(ClaimTypes.Name, value));
            }
            // Mapeia variações de chave de "Email" para o ClaimTypes.Email do C#
            else if (key == "email" || key == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")
            {
                claims.Add(new Claim(ClaimTypes.Email, value));
            }
            else
            {
                claims.Add(new Claim(key, value));
            }
        }
    }

    // Se o token não tiver Claim de Nome mas tiver de E-mail, usa o E-mail como nome do usuário
    if (!claims.Any(c => c.Type == ClaimTypes.Name))
    {
        var emailClaim = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email);
        if (emailClaim != null)
        {
            claims.Add(new Claim(ClaimTypes.Name, emailClaim.Value.Split('@')[0])); // Exibe a parte antes do @
        }
    }

        return claims;
    }

    private static byte[] ParseBase64WithoutPadding(string base64)
    {
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64);
    }
}