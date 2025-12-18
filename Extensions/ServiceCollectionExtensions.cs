using FullstackApp.Models.Configuration;
using FullstackApp.Services.Implementation;
using FullstackApp.Services.Interfaces;
using FullstackApp.State;
using Microsoft.Extensions.Configuration;

namespace FullstackApp.Extensions;

/// <summary>
/// Extension methods for IServiceCollection
/// Centralizes dependency injection configuration
/// Keeps Program.cs clean and maintainable
/// </summary>
/// <remarks>
/// Purpose:
/// - Groups related service registrations together
/// - Makes Program.cs more readable
/// - Easier to maintain and test DI configuration
///
/// Usage in Program.cs:
/// builder.Services.AddApplicationServices();
///
/// Service Lifetimes:
/// - Scoped: New instance per HTTP request/component tree
///   * Services that maintain state during a request
///   * Most business logic services (TaskService, UserService)
///
/// - Singleton: Single instance for entire application
///   * Services with no mutable state or thread-safe state
///   * LocalizationService (configuration doesn't change)
///   * AppState (intentionally shared across all components)
///
/// - Transient: New instance every time requested
///   * Rarely used in Blazor WebAssembly
///   * Services with no state and low initialization cost
///
/// Migration Note:
/// When migrating to API backend:
/// - Replace JsonDataService with ApiDataService
/// - Replace MockAuthService with JwtAuthService
/// - No other changes needed (interface-based injection)
/// </remarks>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register all application services
    /// Call this method in Program.cs after builder.Services initialization
    /// </summary>
    /// <param name="services">Service collection to add services to</param>
    /// <returns>Same service collection for method chaining</returns>
    /// <remarks>
    /// Registration order doesn't matter for DI
    /// Organized by layer for readability:
    /// 1. Data Access Layer (IDataService)
    /// 2. Business Logic Layer (TaskService, UserService, etc.)
    /// 3. Application State (Singletons)
    ///
    /// Example Program.cs:
    /// var builder = WebAssemblyHostBuilder.CreateDefault(args);
    /// builder.Services.AddApplicationServices();
    /// await builder.Build().RunAsync();
    /// </remarks>
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        // =================================================================
        // Data Access Layer
        // =================================================================
        // Scoped: New instance per component tree
        // Uses HttpClient (which is already scoped) to load JSON files
        services.AddScoped<IDataService, JsonDataService>();

        // =================================================================
        // Business Logic Layer
        // =================================================================
        // Scoped: New instance per component tree
        // These services maintain in-memory caches during component lifecycle
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthenticationService, MockAuthService>();

        // =================================================================
        // Singleton Services
        // =================================================================
        // Singleton: One instance for entire application lifetime
        // LocalizationService: Configuration-based, no mutable state
        // Culture changes apply application-wide
        services.AddSingleton<ILocalizationService, LocalizationService>();

        // Singleton: Intentionally shared state across all components
        // AppState: Global application state (filters, loading indicators, etc.)
        // Same state visible to all components
        services.AddSingleton<AppState>();

        // Scoped: Authentication state wrapper
        // AuthenticationState: Wraps auth service with reactive events
        // Shares current user state across entire application
        // Changed to Scoped because it depends on scoped services (IAuthenticationService)
        // In Blazor WebAssembly, scoped = singleton (single scope for entire app)
        services.AddScoped<AuthenticationState>();

        // Return services for method chaining
        // Allows: builder.Services.AddApplicationServices().AddOtherServices();
        return services;
    }

    /// <summary>
    /// Register API-based services instead of mock services
    /// Use this when connecting to a real backend API
    /// </summary>
    /// <param name="services">Service collection to add services to</param>
    /// <param name="configuration">Application configuration</param>
    /// <returns>Same service collection for method chaining</returns>
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Bind API settings from configuration
        var apiSettings = configuration.GetSection("ApiSettings").Get<ApiSettings>();
        if (apiSettings == null || string.IsNullOrEmpty(apiSettings.BaseUrl))
        {
            throw new InvalidOperationException("ApiSettings:BaseUrl is not configured in appsettings.json");
        }

        services.AddSingleton(apiSettings);

        // Register the JWT authorization handler
        services.AddScoped<JwtAuthorizationHandler>();

        // Configure HttpClient with API base URL and JWT handler
        services.AddScoped(sp =>
        {
            var handler = sp.GetRequiredService<JwtAuthorizationHandler>();
            handler.InnerHandler = new HttpClientHandler();

            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(apiSettings.BaseUrl)
            };

            return httpClient;
        });

        // =================================================================
        // Business Logic Layer - API Implementations
        // =================================================================
        services.AddScoped<ITaskService, ApiTaskService>();
        services.AddScoped<IUserService, ApiUserService>();
        services.AddScoped<IAuthenticationService, ApiAuthenticationService>();

        // =================================================================
        // Singleton Services
        // =================================================================
        services.AddSingleton<ILocalizationService, LocalizationService>();
        services.AddSingleton<AppState>();
        services.AddScoped<AuthenticationState>();

        return services;
    }
}
