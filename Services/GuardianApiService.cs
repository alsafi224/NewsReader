using System.Net.Http.Json;
using NewsReaderApp.Models;

namespace NewsReaderApp.Services;

public class GuardianApiService
{
    private readonly HttpClient _httpClient;
    private const string ApiKey = "7356ee17-8aa3-458f-bb64-debfdbff4688";
    private const string BaseUrl = "https://content.guardianapis.com/search";

    public GuardianApiService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<Article>> GetNewsAsync(string query = "", string section = "")
    {
        try
        {
            var url = $"{BaseUrl}?api-key={ApiKey}&show-fields=all";

            if (!string.IsNullOrWhiteSpace(query))
            {
                url += $"&q={Uri.EscapeDataString(query)}";
            }

            if (!string.IsNullOrWhiteSpace(section) && section != "All")
            {
                url += $"&section={section.ToLower()}";
            }

            var response = await _httpClient.GetFromJsonAsync<GuardianResponse>(url);
            return response?.Response?.Results?.ToList() ?? new List<Article>();
        }
        catch (Exception ex)
        {
            // In a real app, we might log this or bubble it up
            Console.WriteLine($"Error fetching news: {ex.Message}");
            return new List<Article>();
        }
    }
}
