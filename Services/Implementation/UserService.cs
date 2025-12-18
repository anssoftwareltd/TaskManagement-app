using FullstackApp.Models.Domain;
using FullstackApp.Models.DTOs;
using FullstackApp.Services.Interfaces;

namespace FullstackApp.Services.Implementation;

/// <summary>
/// User management service implementation
/// Handles user CRUD operations with in-memory caching
/// Data loaded from users.json on first access (lazy loading)
/// </summary>
/// <remarks>
/// Architecture:
/// - Lazy loading: Data loaded from JSON only when first accessed
/// - In-memory caching: Keeps loaded users in _users list for performance
/// - Soft delete: Uses IsActive flag instead of removing users
///
/// Lifecycle:
/// 1. First call to any method triggers EnsureDataLoadedAsync()
/// 2. Users loaded from users.json via IDataService
/// 3. All subsequent operations work with in-memory _users list
/// 4. Changes persist only during session (no write-back to JSON)
///
/// Migration to API:
/// - Replace IDataService calls with HTTP endpoints
/// - Remove in-memory caching (API handles data storage)
/// - Add proper error handling for network failures
/// </remarks>
public class UserService : IUserService
{
    private readonly IDataService _dataService;
    private List<User> _users = new();

    /// <summary>
    /// Constructor with dependency injection
    /// </summary>
    /// <param name="dataService">Data access service for loading users</param>
    public UserService(IDataService dataService)
    {
        _dataService = dataService;
    }

    /// <summary>
    /// Ensure users data is loaded from JSON file
    /// Called internally before any data operation
    /// Uses lazy loading pattern - loads once and caches in memory
    /// </summary>
    /// <remarks>
    /// Performance optimization:
    /// - Only loads data on first access
    /// - Subsequent calls do nothing (_users.Any() check)
    /// - Avoids repeated JSON file reads
    ///
    /// When migrating to API:
    /// - Remove this method
    /// - Each method calls API directly
    /// - API handles caching and data management
    /// </remarks>
    private async Task EnsureDataLoadedAsync()
    {
        if (!_users.Any())
        {
            _users = await _dataService.LoadDataAsync<User>("users.json");
        }
    }

    /// <summary>
    /// Get all active users
    /// </summary>
    public async Task<List<User>> GetAllUsersAsync()
    {
        await EnsureDataLoadedAsync();

        // Return only active users
        // Inactive users are hidden from lists
        return _users.Where(u => u.IsActive).ToList();
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    public async Task<User?> GetUserByIdAsync(int id)
    {
        await EnsureDataLoadedAsync();

        return _users.FirstOrDefault(u => u.Id == id);
    }

    /// <summary>
    /// Get user by username (case-insensitive)
    /// Used by authentication service during login
    /// </summary>
    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        await EnsureDataLoadedAsync();

        // Case-insensitive comparison
        return _users.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    /// <remarks>
    /// Auto-generates:
    /// - Id: Max existing ID + 1 (or 1 if no users exist)
    /// - CreatedDate: Current timestamp
    /// - IsActive: From DTO or true by default
    /// - LastLoginDate: null until first login
    ///
    /// Note: Username uniqueness should be validated before calling this method
    /// Future: Add validation and throw exception if username exists
    /// </remarks>
    public async Task<User> CreateUserAsync(UserDto userDto)
    {
        await EnsureDataLoadedAsync();

        // Generate new ID (max + 1 or 1 if empty)
        var newId = _users.Any() ? _users.Max(u => u.Id) + 1 : 1;

        // Create new user from DTO
        var user = new User
        {
            Id = newId,
            Username = userDto.Username,
            Email = userDto.Email,
            FullName = userDto.FullName,
            Role = userDto.Role,
            IsActive = userDto.IsActive,
            CreatedDate = DateTime.Now,
            LastLoginDate = null // Will be set on first login
        };

        // Add to in-memory list
        _users.Add(user);

        // Attempt to save (will be no-op in current implementation)
        await _dataService.SaveDataAsync("users.json", _users);

        return user;
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    /// <exception cref="InvalidOperationException">If user not found</exception>
    /// <remarks>
    /// Updates: Username, Email, FullName, Role, IsActive
    /// Preserves: Id, CreatedDate, LastLoginDate (system-managed)
    ///
    /// LastLoginDate is managed by AuthenticationService, not user management
    /// </remarks>
    public async Task<User> UpdateUserAsync(int id, UserDto userDto)
    {
        await EnsureDataLoadedAsync();

        // Find user to update
        var user = await GetUserByIdAsync(id);
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {id} not found");
        }

        // Update properties from DTO
        user.Username = userDto.Username;
        user.Email = userDto.Email;
        user.FullName = userDto.FullName;
        user.Role = userDto.Role;
        user.IsActive = userDto.IsActive;

        // Note: CreatedDate and LastLoginDate are NOT updated
        // These are system-managed fields

        // Attempt to save changes
        await _dataService.SaveDataAsync("users.json", _users);

        return user;
    }

    /// <summary>
    /// Delete a user (soft delete - sets IsActive to false)
    /// </summary>
    /// <remarks>
    /// Soft Delete Approach:
    /// - Sets IsActive = false instead of removing from list
    /// - Preserves user data and task relationships
    /// - User won't appear in GetAllUsersAsync() results
    /// - User won't be available for task assignment
    /// - Existing tasks still reference this user (historical data preserved)
    ///
    /// Why not hard delete?
    /// - Tasks have CreatedByUserId and AssignedToUserId foreign keys
    /// - Deleting user would break these references
    /// - Soft delete maintains data integrity
    ///
    /// Reactivating users:
    /// - Admin can update user and set IsActive back to true
    /// </remarks>
    public async Task DeleteUserAsync(int id)
    {
        await EnsureDataLoadedAsync();

        var user = await GetUserByIdAsync(id);
        if (user != null)
        {
            // Soft delete - just mark as inactive
            user.IsActive = false;

            // Attempt to save changes
            await _dataService.SaveDataAsync("users.json", _users);
        }
    }
}
