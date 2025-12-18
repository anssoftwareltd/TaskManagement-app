using System.Net.Http.Json;
using Microsoft.JSInterop;
using FullstackApp.Models.Domain;
using FullstackApp.Models.Domain.Enums;
using FullstackApp.Models.DTOs.Api;
using FullstackApp.Services.Interfaces;

namespace FullstackApp.Services.Implementation;

/// <summary>
/// API-based authentication service with JWT token management
/// Communicates with backend API for user authentication
/// </summary>
public class ApiAuthenticationService : IAuthenticationService
{
    private readonly HttpClient _httpClient;
    private readonly IJSRuntime _jsRuntime;
    private User? _currentUser;
    private const string TokenKey = "authToken";
    private const string UserKey = "currentUser";

    public event EventHandler? AuthenticationStateChanged;

    public ApiAuthenticationService(HttpClient httpClient, IJSRuntime jsRuntime)
    {
        _httpClient = httpClient;
        _jsRuntime = jsRuntime;
    }

    /// <summary>
    /// Initialize authentication state from stored token
    /// Should be called on application startup
    /// </summary>
    public async Task InitializeAsync()
    {
        try
        {
            var token = await GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                var userJson = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", UserKey);
                if (!string.IsNullOrEmpty(userJson))
                {
                    _currentUser = System.Text.Json.JsonSerializer.Deserialize<User>(userJson);
                    SetAuthorizationHeader(token);
                }
            }
        }
        catch
        {
            // If initialization fails, user remains logged out
            await ClearAuthenticationAsync();
        }
    }

    /// <summary>
    /// Register a new user
    /// </summary>
    public async Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/register", request);

            if (response.IsSuccessStatusCode)
            {
                var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
                if (authResponse != null)
                {
                    await StoreAuthenticationAsync(authResponse);
                    return (true, "Registration successful");
                }
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return (false, "Registration failed: Please check your information and try again");
            }

            return (false, $"Registration failed: Unable to complete registration");
        }
        catch (Exception ex)
        {
            return (false, $"Registration failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Login with email and password
    /// </summary>
    public async Task<(bool Success, string Message)> LoginAsync(string email, string password)
    {
        try
        {
            var request = new LoginRequest { Email = email, Password = password };
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", request);

            if (response.IsSuccessStatusCode)
            {
                var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
                if (authResponse != null)
                {
                    await StoreAuthenticationAsync(authResponse);
                    return (true, "Login successful");
                }
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return (false, "Login failed: Invalid email or password");
            }

            return (false, "Login failed: Unable to complete login. Please try again");
        }
        catch (Exception ex)
        {
            return (false, $"Login failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Mock login method for backward compatibility
    /// This is no longer used with API authentication
    /// </summary>
    public Task LoginAsync(int userId)
    {
        throw new NotSupportedException("Use LoginAsync(email, password) instead");
    }

    public async Task<User?> GetCurrentUserAsync()
    {
        if (_currentUser == null)
        {
            await InitializeAsync();
        }
        return _currentUser;
    }

    public async Task LogoutAsync()
    {
        await ClearAuthenticationAsync();
        AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task<bool> IsInRoleAsync(UserRole role)
    {
        var user = await GetCurrentUserAsync();
        return user?.Role == role;
    }

    private async Task StoreAuthenticationAsync(AuthResponse authResponse)
    {
        // Convert API response to domain User model
        _currentUser = new User
        {
            Id = authResponse.Id,
            Username = authResponse.Email,
            Email = authResponse.Email,
            FullName = $"{authResponse.FirstName} {authResponse.LastName}",
            Role = authResponse.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                ? UserRole.Administrator
                : UserRole.User,
            IsActive = true,
            CreatedDate = DateTime.Now,
            LastLoginDate = DateTime.Now
        };

        // Store token and user in localStorage
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, authResponse.Token);
        var userJson = System.Text.Json.JsonSerializer.Serialize(_currentUser);
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", UserKey, userJson);

        // Set authorization header for future requests
        SetAuthorizationHeader(authResponse.Token);

        // Notify state change
        AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
    }

    private async Task ClearAuthenticationAsync()
    {
        _currentUser = null;
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", UserKey);
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    private async Task<string?> GetTokenAsync()
    {
        try
        {
            return await _jsRuntime.InvokeAsync<string>("localStorage.getItem", TokenKey);
        }
        catch
        {
            return null;
        }
    }

    private void SetAuthorizationHeader(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }
}
