using System.Security.Claims;
using ApiContracts;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.JSInterop;

namespace BlazorApp.Auth;

public class SimpleAuthProvider : AuthenticationStateProvider
{
    private const string StorageKey = "currentUser";

    private readonly HttpClient httpClient;
    private readonly IJSRuntime jsRuntime;

    public SimpleAuthProvider(HttpClient httpClient, IJSRuntime jsRuntime)
    {
        this.httpClient = httpClient;
        this.jsRuntime = jsRuntime;
    }

    public async Task Login(string userName, string password)
    {
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("auth/login",
            new LoginRequest { Username = userName, Password = password });
        string content = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(content);
        }

        // The API returns a JWT. Cache it in the browser, so a refresh doesn't log the user out.
        await jsRuntime.InvokeVoidAsync("sessionStorage.setItem", StorageKey, content);

        ClaimsPrincipal claimsPrincipal = CreateClaimsPrincipal(content);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(claimsPrincipal)));
    }

    public async Task Logout()
    {
        await jsRuntime.InvokeVoidAsync("sessionStorage.setItem", StorageKey, "");
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new())));
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        string? token;
        try
        {
            token = await jsRuntime.InvokeAsync<string?>("sessionStorage.getItem", StorageKey);
        }
        catch (InvalidOperationException)
        {
            // JavaScript isn't available yet during prerendering
            return new AuthenticationState(new());
        }

        if (string.IsNullOrEmpty(token))
        {
            return new AuthenticationState(new());
        }

        return new AuthenticationState(CreateClaimsPrincipal(token));
    }

    // We only read the claims here; the API is the one that validates the token.
    private static ClaimsPrincipal CreateClaimsPrincipal(string token)
    {
        JsonWebToken jwt = new(token);

        List<Claim> claims = new()
        {
            new Claim(ClaimTypes.Name, jwt.GetClaim("Username").Value),
            new Claim("Id", jwt.GetClaim("Id").Value)
            // Add more claims here with your own claim type as a string, e.g.:
            // new Claim("Role", jwt.GetClaim("Role").Value)
        };

        ClaimsIdentity identity = new ClaimsIdentity(claims, "apiauth");
        return new ClaimsPrincipal(identity);
    }
}
