using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.JSInterop;

namespace ChatApp.Client.Services;

public class AuthService(HttpClient http, IJSRuntime js)
{
    public string? Token { get; private set; }
    public string? Username { get; private set; }
    public string? City { get; private set; }
    public int UserId { get; private set; }
    public bool IsLoggedIn => Token is not null;

    public async Task InitAsync()
    {
        try
        {
            Token = await js.InvokeAsync<string?>("localStorage.getItem", "token");
            Username = await js.InvokeAsync<string?>("localStorage.getItem", "username");
            City = await js.InvokeAsync<string?>("localStorage.getItem", "city");
            var id = await js.InvokeAsync<string?>("localStorage.getItem", "userId");
            if (int.TryParse(id, out var parsed)) UserId = parsed;
        }
        catch { }
    }

    public async Task<string?> RegisterAsync(string username, string password, string city)
    {
        try
        {
            var res = await http.PostAsJsonAsync("api/auth/register", new { username, password, city });
            if (res.IsSuccessStatusCode) return null;
            var body = await res.Content.ReadAsStringAsync();
            return string.IsNullOrWhiteSpace(body) ? "Registration failed." : body.Trim('"');
        }
        catch (Exception ex) { return $"Cannot reach server: {ex.Message}"; }
    }

    public async Task<string?> LoginAsync(string username, string password)
    {
        try
        {
            var res = await http.PostAsJsonAsync("api/auth/login", new { username, password });
            if (!res.IsSuccessStatusCode)
            {
                var body = await res.Content.ReadAsStringAsync();
                return string.IsNullOrWhiteSpace(body) ? "Login failed." : body.Trim('"');
            }
            var json = await res.Content.ReadFromJsonAsync<JsonElement>();
            Token = json.GetProperty("token").GetString();
            Username = json.GetProperty("username").GetString();
            City = json.GetProperty("city").GetString();
            UserId = json.GetProperty("userId").GetInt32();
            await js.InvokeVoidAsync("localStorage.setItem", "token", Token);
            await js.InvokeVoidAsync("localStorage.setItem", "username", Username);
            await js.InvokeVoidAsync("localStorage.setItem", "city", City);
            await js.InvokeVoidAsync("localStorage.setItem", "userId", UserId.ToString());
            return null;
        }
        catch (Exception ex) { return $"Cannot reach server: {ex.Message}"; }
    }

    public async Task LogoutAsync()
    {
        Token = null; Username = null; City = null; UserId = 0;
        try
        {
            foreach (var key in new[] { "token", "username", "city", "userId" })
                await js.InvokeVoidAsync("localStorage.removeItem", key);
        }
        catch { }
    }
}
