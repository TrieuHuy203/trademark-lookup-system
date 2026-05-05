using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

public class ImageCompareService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiBaseUrl = "http://localhost:8000"; // Đổi nếu API chạy port khác

    public ImageCompareService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> ComparePhashAsync(IFormFile file1, IFormFile file2)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(file1.OpenReadStream()), "file1", file1.FileName);
        content.Add(new StreamContent(file2.OpenReadStream()), "file2", file2.FileName);

        var response = await _httpClient.PostAsync($"{_apiBaseUrl}/phash", content);
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> CompareOrbAsync(IFormFile file1, IFormFile file2)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(file1.OpenReadStream()), "file1", file1.FileName);
        content.Add(new StreamContent(file2.OpenReadStream()), "file2", file2.FileName);

        var response = await _httpClient.PostAsync($"{_apiBaseUrl}/orb", content);
        return await response.Content.ReadAsStringAsync();
    }
}
