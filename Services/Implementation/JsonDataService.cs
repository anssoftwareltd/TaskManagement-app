using System.Net.Http.Json;
using FullstackApp.Services.Interfaces;

namespace FullstackApp.Services.Implementation;

/// <summary>
/// JSON file-based data persistence implementation
/// Loads data from static JSON files in wwwroot/sample-data/
/// Uses HttpClient to fetch files (standard Blazor WebAssembly approach)
/// </summary>
/// <remarks>
/// Current Implementation:
/// - LoadDataAsync: Reads JSON files via HttpClient (works in WebAssembly)
/// - SaveDataAsync: Placeholder - cannot write files in browser environment
///
/// Limitations:
/// - Data changes are in-memory only
/// - Refreshing the page reloads original JSON files
/// - No persistence of user changes
///
/// Solutions for Persistence:
/// 1. Migrate to REST API backend (recommended for production)
/// 2. Use IndexedDB via JSInterop for client-side storage
/// 3. Use localStorage via JSInterop (limited to 5-10MB)
///
/// When migrating to API:
/// - Create new ApiDataService implementing IDataService
/// - Replace LoadDataAsync with HttpClient.GetFromJsonAsync to API endpoints
/// - Replace SaveDataAsync with HttpClient.PostAsJsonAsync/PutAsJsonAsync
/// - No changes needed in consuming services (UserService, TaskService)
/// </remarks>
public class JsonDataService : IDataService
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Constructor with dependency injection
    /// </summary>
    /// <param name="httpClient">HttpClient configured with base address to wwwroot</param>
    /// <remarks>
    /// HttpClient is configured in Program.cs with BaseAddress set to application root
    /// This allows accessing wwwroot files via relative URLs
    /// </remarks>
    public JsonDataService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Load data from JSON file in wwwroot/sample-data/
    /// </summary>
    /// <typeparam name="T">Type of data to load</typeparam>
    /// <param name="filename">JSON filename (e.g., "users.json")</param>
    /// <returns>List of entities, or empty list if file not found</returns>
    /// <remarks>
    /// Path resolution: filename "users.json" -> wwwroot/sample-data/users.json
    ///
    /// Error handling:
    /// - Returns empty list if file doesn't exist
    /// - Returns empty list if JSON is invalid
    /// - Graceful failure prevents app crashes
    ///
    /// Example usage:
    /// var users = await LoadDataAsync&lt;User&gt;("users.json");
    /// </remarks>
    public async Task<List<T>> LoadDataAsync<T>(string filename)
    {
        try
        {
            // Load from wwwroot/sample-data/{filename}
            // HttpClient.BaseAddress is set to app root in Program.cs
            var data = await _httpClient.GetFromJsonAsync<List<T>>($"sample-data/{filename}");

            // Return data or empty list if null
            return data ?? new List<T>();
        }
        catch (HttpRequestException)
        {
            // File not found or network error
            // Return empty list to allow app to continue
            return new List<T>();
        }
        catch (Exception)
        {
            // JSON parsing error or other issue
            // Return empty list to prevent crash
            return new List<T>();
        }
    }

    /// <summary>
    /// Save data to storage (NOT IMPLEMENTED in WebAssembly)
    /// </summary>
    /// <typeparam name="T">Type of data to save</typeparam>
    /// <param name="filename">Target filename</param>
    /// <param name="data">Data to save</param>
    /// <returns>Completed task</returns>
    /// <remarks>
    /// IMPORTANT LIMITATION:
    /// Blazor WebAssembly cannot write to wwwroot files
    /// This method is a placeholder for API migration
    ///
    /// Current behavior:
    /// - Does nothing (data changes are lost on page refresh)
    /// - Services keep data in-memory during session
    ///
    /// Future implementations:
    /// 1. API Backend (recommended):
    ///    await _httpClient.PostAsJsonAsync($"api/{endpoint}", data);
    ///
    /// 2. IndexedDB (client-side persistence):
    ///    await JS.InvokeVoidAsync("indexedDB.save", filename, data);
    ///
    /// 3. LocalStorage (simple but limited):
    ///    await JS.InvokeVoidAsync("localStorage.setItem", filename, JsonSerializer.Serialize(data));
    ///
    /// For now, services cache data in-memory and changes persist during session only
    /// </remarks>
    public async Task SaveDataAsync<T>(string filename, List<T> data)
    {
        // Placeholder implementation
        // In WebAssembly, we cannot write to files
        // Data is kept in-memory by services until page refresh

        // Future: Implement using JSInterop to localStorage or IndexedDB
        // await JS.InvokeVoidAsync("localStorage.setItem", filename, JsonSerializer.Serialize(data));

        // For now, just complete the task
        await Task.CompletedTask;

        // TODO: Implement persistence when migrating to API backend or using JSInterop
    }
}
