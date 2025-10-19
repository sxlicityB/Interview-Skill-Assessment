using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SkillAssessment.Task_2.ConnectionConfiguration;

public static class ConnectionConfiguration
{
    public static async Task<List<T>?> TryGetAsync<T>(string? url)
    {
        try
        {
            using var httpClient = HttpClientFactory.CreateUnsafeHttpClient();
            var response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Request failed with status code: {response.StatusCode}");
                return null;
            }

            return await response.Content.ReadFromJsonAsync<List<T>>();
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Request error: {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
            return null;
        }
    }
}