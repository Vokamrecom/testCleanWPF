using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using TestCleanWpf.Models;

namespace TestCleanWpf.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://petstore.swagger.io/v2";

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(BaseUrl);
    }

    public async Task<string?> LoginAsync(string username, string password)
    {
        try
        {
            var queryParams = $"username={Uri.EscapeDataString(username)}&password={Uri.EscapeDataString(password)}";
            var fullUrl = $"{BaseUrl}/user/login?{queryParams}";
            var response = await _httpClient.GetAsync(fullUrl);
            
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return "authenticated";
            }
            
            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<bool> LogoutAsync()
    {
        try
        {
            var fullUrl = $"{BaseUrl}/user/logout";
            var response = await _httpClient.GetAsync(fullUrl);
            return response.IsSuccessStatusCode;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> RegisterAsync(RegistrationRequest request)
    {
        try
        {
            var user = new User
            {
                Username = request.Username,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Password = request.Password,
                Phone = request.Phone,
                UserStatus = 0
            };

            var fullUrl = $"{BaseUrl}/user";
            var response = await _httpClient.PostAsJsonAsync(fullUrl, user);
            return response.IsSuccessStatusCode;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<User?> GetUserAsync(string username)
    {
        try
        {
            var fullUrl = $"{BaseUrl}/user/{Uri.EscapeDataString(username)}";
            var response = await _httpClient.GetAsync(fullUrl);
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<User>(json, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
            }
            
            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
