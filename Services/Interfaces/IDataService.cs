namespace FullstackApp.Services.Interfaces;

/// <summary>
/// Generic data access interface
/// Abstracts JSON file operations - easily replaceable with HTTP API calls
/// This interface enables easy migration from JSON files to REST API backend
/// </summary>
/// <remarks>
/// Current implementation: JsonDataService loads from wwwroot/sample-data/*.json
/// Future implementation: ApiDataService will make HTTP calls to backend API
/// No changes needed in consuming services when switching implementations
/// </remarks>
public interface IDataService
{
    /// <summary>
    /// Load data from a JSON file (current) or API endpoint (future)
    /// </summary>
    /// <typeparam name="T">Type of data to load</typeparam>
    /// <param name="filename">JSON filename (current) or API endpoint name (future)</param>
    /// <returns>List of entities of type T</returns>
    /// <example>
    /// Current: LoadDataAsync&lt;User&gt;("users.json") -> reads wwwroot/sample-data/users.json
    /// Future:  LoadDataAsync&lt;User&gt;("users") -> GET api/users
    /// </example>
    Task<List<T>> LoadDataAsync<T>(string filename);

    /// <summary>
    /// Save data to storage
    /// </summary>
    /// <typeparam name="T">Type of data to save</typeparam>
    /// <param name="filename">JSON filename (current) or API endpoint name (future)</param>
    /// <param name="data">List of entities to save</param>
    /// <returns>Task</returns>
    /// <remarks>
    /// Current limitation: Blazor WebAssembly cannot write to files
    /// Data is kept in-memory only during session
    /// Future: Will POST/PUT to API for persistence
    /// Consider implementing IndexedDB via JSInterop for client-side persistence
    /// </remarks>
    Task SaveDataAsync<T>(string filename, List<T> data);
}
