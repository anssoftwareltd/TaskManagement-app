using System.Net.Http.Json;
using FullstackApp.Models.Domain;
using FullstackApp.Models.Domain.Enums;
using FullstackApp.Models.DTOs;
using FullstackApp.Models.DTOs.Api;
using FullstackApp.Services.Interfaces;

namespace FullstackApp.Services.Implementation;

/// <summary>
/// API-based user service
/// Communicates with backend API for user management operations
/// </summary>
public class ApiUserService : IUserService
{
    private readonly HttpClient _httpClient;

    public ApiUserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        var response = await _httpClient.GetAsync("api/User");
        response.EnsureSuccessStatusCode();

        var apiUsers = await response.Content.ReadFromJsonAsync<List<UserResponse>>();
        return apiUsers?.Select(MapToUser).ToList() ?? new List<User>();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/User/{id}");
            response.EnsureSuccessStatusCode();

            var apiUser = await response.Content.ReadFromJsonAsync<UserResponse>();
            return apiUser != null ? MapToUser(apiUser) : null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        // Get all users and filter by username/email
        var users = await GetAllUsersAsync();
        return users.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) ||
            u.Email.Equals(username, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<User> CreateUserAsync(UserDto userDto)
    {
        var request = new CreateUserRequest
        {
            FirstName = GetFirstName(userDto.FullName),
            LastName = GetLastName(userDto.FullName),
            Email = userDto.Email,
            PhoneNumber = string.Empty,
            Password = "DefaultPassword123!", // Default password
            Role = userDto.Role == UserRole.Administrator ? "Admin" : "User"
        };

        var response = await _httpClient.PostAsJsonAsync("api/Users", request);
        response.EnsureSuccessStatusCode();

        var apiUser = await response.Content.ReadFromJsonAsync<UserResponse>();
        if (apiUser == null)
        {
            throw new InvalidOperationException("Failed to create user");
        }

        return MapToUser(apiUser);
    }

    public async Task<User> UpdateUserAsync(int id, UserDto userDto)
    {
        var request = new UpdateUserRequest
        {
            FirstName = GetFirstName(userDto.FullName),
            LastName = GetLastName(userDto.FullName),
            PhoneNumber = string.Empty,
            Role = userDto.Role == UserRole.Administrator ? "Admin" : "User",
            IsActive = userDto.IsActive
        };

        var response = await _httpClient.PutAsJsonAsync($"api/Users/{id}", request);
        response.EnsureSuccessStatusCode();

        // Fetch the updated user
        var updatedUser = await GetUserByIdAsync(id);
        if (updatedUser == null)
        {
            throw new InvalidOperationException($"User with ID {id} not found after update");
        }

        return updatedUser;
    }

    public async Task DeleteUserAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/User/{id}");
        response.EnsureSuccessStatusCode();
    }

    private User MapToUser(UserResponse apiUser)
    {
        return new User
        {
            Id = apiUser.Id,
            Username = apiUser.Email,
            Email = apiUser.Email,
            FullName = $"{apiUser.FirstName} {apiUser.LastName}",
            Role = apiUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                ? UserRole.Administrator
                : UserRole.User,
            IsActive = true,
            CreatedDate = apiUser.CreatedDate ?? DateTime.Now,
            LastLoginDate = null
        };
    }

    private string GetFirstName(string fullName)
    {
        var parts = fullName.Split(' ', 2);
        return parts.Length > 0 ? parts[0] : fullName;
    }

    private string GetLastName(string fullName)
    {
        var parts = fullName.Split(' ', 2);
        return parts.Length > 1 ? parts[1] : string.Empty;
    }
}
