using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Services;

/// <summary>
/// Helpers for reading Web API responses. Error responses are turned into exceptions
/// carrying the ProblemDetails title sent by the API.
/// </summary>
internal static class HttpResponseExtensions
{
    public static async Task<T> ReadOrThrowAsync<T>(this HttpResponseMessage response)
    {
        await response.ThrowIfErrorAsync();
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    public static async Task ThrowIfErrorAsync(this HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        string message = $"Request failed with status {(int)response.StatusCode}";
        try
        {
            ProblemDetails? problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            if (!string.IsNullOrWhiteSpace(problem?.Title))
            {
                message = problem.Title;
            }
        }
        catch (Exception)
        {
            // Body was not ProblemDetails; keep the generic message.
        }

        throw new HttpRequestException(message, null, response.StatusCode);
    }
}
