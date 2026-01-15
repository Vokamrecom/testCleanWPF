namespace TestCleanWpf.Models;

public class AuthState
{
    public bool IsAuthenticated { get; set; }
    public string? Username { get; set; }
    public string? Token { get; set; }
    public User? CurrentUser { get; set; }
}
