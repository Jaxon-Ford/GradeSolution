using Grade.Shared.Models;

namespace Grade.Web.Service;

public class GradeApiService
{
    private readonly HttpClient _httpClient;

    public GradeApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Grades?> GetGrade(int percentage)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/grades/calculate",
            new Grades {Percentage = percentage});
        
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Grades>();
    }
}