using System.Net.Http.Headers;
using VisualNotes.Web.Services;

namespace VisualNotes.Web.Auth;

public class JwtAuthorizationHandler : DelegatingHandler
{
    private readonly LocalStorageService _localStorage;

    public JwtAuthorizationHandler(LocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, 
        CancellationToken cancellationToken)
    {
        // 1. Busca o token salvo no LocalStorage
        var token = await _localStorage.GetItemAsync<string>("authToken");

        // 2. Se o token existir, injeta no cabeçalho Authorization da requisição
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        // 3. Continua o envio normal da requisição para a API
        return await base.SendAsync(request, cancellationToken);
    }
}