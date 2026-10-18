using System.Text;
using System.Text.Json;

namespace JsonPlaceholderClient;

public static class HttpClientJsonExtensions
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };
    
    public static Task<HttpResponseMessage> PostAsJsonAsync<TModel>(this HttpClient client, string requestUri, TModel model)
    {
        var json = JsonSerializer.Serialize(model);
        StringContent content = new(json, Encoding.UTF8, "application/json");
        return client.PostAsync(requestUri, content);
    }
    
    public static Task<HttpResponseMessage> PutAsJsonAsync<TModel>(this HttpClient client, string requestUri, TModel model)
    {
        var json = JsonSerializer.Serialize(model);
        StringContent content = new(json, Encoding.UTF8, "application/json");
        return client.PutAsync(requestUri, content);
    }
    
    public static async Task<ICollection<TModel>> GetAsJsonAsync<TModel>(this HttpClient client, string requestUri)
    {
        var json = await client.GetStringAsync(requestUri);
        return JsonSerializer.Deserialize<ICollection<TModel>>(json, Options) ?? [];
    }
    
    public static async Task<TModel> ReadAsJsonAsync<TModel>(this HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<TModel>(json, Options)!;
    }
}