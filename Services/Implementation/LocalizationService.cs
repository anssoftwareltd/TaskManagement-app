using FullstackApp.Services.Interfaces;
using Microsoft.JSInterop;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace FullstackApp.Services.Implementation;

/// <summary>
/// Localization service implementation
/// Manages application language/culture and resource string retrieval
/// Supports multiple languages via .resx resource files
/// </summary>
/// <remarks>
/// Resource File Structure:
/// - Resources.resx (English - default/fallback language)
/// - Resources.nl.resx (Dutch translations)
/// - Add more .resx files for additional languages
///
/// Resource files location: Resources/Localization/
///
/// How it works:
/// 1. ResourceManager loads appropriate .resx based on CurrentCulture
/// 2. GetString(key) retrieves localized value for that key
/// 3. If translation missing, falls back to default (English)
/// 4. If key not found at all, returns the key itself (graceful failure)
///
/// Adding a new language:
/// 1. Create Resources.[culture].resx (e.g., Resources.fr.resx for French)
/// 2. Copy all keys from Resources.resx
/// 3. Translate values to new language
/// 4. Add CultureInfo to SupportedCultures list in constructor
/// 5. That's it! Language will appear in language switcher
///
/// Culture codes:
/// - en-US: English (United States)
/// - nl-NL: Dutch (Netherlands)
/// - fr-FR: French (France)
/// - de-DE: German (Germany)
/// - etc.
/// </remarks>
public class LocalizationService : ILocalizationService
{
    private CultureInfo _currentCulture;
    private readonly ResourceManager _resourceManager;
    private readonly IJSRuntime _jsRuntime;
    private const string CULTURE_STORAGE_KEY = "app-culture";

    /// <summary>
    /// List of supported cultures/languages
    /// Add new cultures here when resource files are added
    /// </summary>
    /// <remarks>
    /// Each culture needs a corresponding .resx file:
    /// - en-US uses Resources.resx
    /// - nl-NL uses Resources.nl.resx
    ///
    /// Used to populate language selection dropdown
    /// </remarks>
    public List<CultureInfo> SupportedCultures { get; }

    /// <summary>
    /// Get current application culture/language
    /// </summary>
    public CultureInfo CurrentCulture => _currentCulture;

    /// <summary>
    /// Constructor initializes ResourceManager and supported cultures
    /// </summary>
    /// <param name="jsRuntime">JavaScript runtime for localStorage access</param>
    /// <remarks>
    /// ResourceManager setup:
    /// - Base name: "FullstackApp.Resources.Localization.Resources"
    ///   This corresponds to Resources.resx file location
    /// - Assembly: GetExecutingAssembly() finds the resx files in current project
    ///
    /// Initial culture:
    /// - Uses CultureInfo.CurrentCulture from system
    /// - On first load, typically browser's language preference
    /// - Can be changed via ChangeCultureAsync()
    ///
    /// JSRuntime:
    /// - Injected from DI container
    /// - Used to access browser localStorage for culture persistence
    /// </remarks>
    public LocalizationService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;

        // Initialize supported cultures
        // Add more languages here as resource files are created
        SupportedCultures = new List<CultureInfo>
        {
            new CultureInfo("en-US"),  // English (United States)
            new CultureInfo("nl-NL")   // Dutch (Netherlands)
        };

        // Set initial culture (from system/browser)
        _currentCulture = CultureInfo.CurrentCulture;

        // If current culture not in supported list, fall back to English
        if (!SupportedCultures.Any(c => c.Name == _currentCulture.Name))
        {
            _currentCulture = SupportedCultures.First(); // Default to English
        }

        // Initialize ResourceManager
        // Points to Resources.resx and its culture-specific variants
        _resourceManager = new ResourceManager(
            "FullstackApp.Resources.Localization.Resources",
            Assembly.GetExecutingAssembly()
        );
    }

    /// <summary>
    /// Initialize the localization service
    /// Loads saved culture preference from localStorage
    /// </summary>
    /// <remarks>
    /// This is typically called in Program.cs after builder.Build()
    ///
    /// Process:
    /// 1. Reads saved culture from localStorage
    /// 2. Applies saved culture if valid
    /// 3. Falls back to default if no saved preference
    /// </remarks>
    public async Task InitializeAsync()
    {
        try
        {
            // Try to load saved culture from localStorage
            var savedCulture = await _jsRuntime.InvokeAsync<string?>(
                "localStorage.getItem",
                CULTURE_STORAGE_KEY
            );

            if (!string.IsNullOrEmpty(savedCulture))
            {
                // Apply saved culture without saving again (avoid redundant write)
                await SetCultureInternalAsync(savedCulture, saveToStorage: false);
            }
        }
        catch
        {
            // If localStorage is not available or any error occurs, just use default
            // This can happen in some browsers with strict privacy settings
        }
    }

    /// <summary>
    /// Get localized string for a given key
    /// </summary>
    /// <param name="key">Resource key (e.g., "AppTitle", "Dashboard")</param>
    /// <returns>Localized string or key itself if not found</returns>
    /// <remarks>
    /// Lookup process:
    /// 1. Try to get value from current culture's .resx file
    /// 2. If not found, fall back to default (Resources.resx)
    /// 3. If still not found, return the key itself
    ///
    /// Example:
    /// GetString("AppTitle")
    /// - en-US: Returns "Task Management System" from Resources.resx
    /// - nl-NL: Returns "Taakbeheersysteem" from Resources.nl.resx
    ///
    /// Graceful failure:
    /// - Returns key if translation missing
    /// - Prevents UI from showing error messages
    /// - Makes it obvious which translations are missing (shows key)
    ///
    /// Best practice:
    /// Use ResourceKeys constants for type safety:
    /// GetString(ResourceKeys.AppTitle) instead of GetString("AppTitle")
    /// </remarks>
    public string GetString(string key)
    {
        try
        {
            // Get string from ResourceManager for current culture
            var value = _resourceManager.GetString(key, _currentCulture);

            // Return value or key if not found (graceful fallback)
            return value ?? key;
        }
        catch
        {
            // If any error occurs, return the key itself
            // This prevents crashes and makes missing translations obvious
            return key;
        }
    }

    /// <summary>
    /// Change the application language/culture
    /// </summary>
    /// <param name="cultureName">Culture code (e.g., "en-US", "nl-NL")</param>
    /// <remarks>
    /// Process:
    /// 1. Validate culture is in SupportedCultures list
    /// 2. Update _currentCulture
    /// 3. Update CultureInfo.CurrentCulture (affects date/number formatting)
    /// 4. Update CultureInfo.CurrentUICulture (affects resource loading)
    /// 5. Save preference to localStorage for persistence
    ///
    /// Important for Blazor WebAssembly:
    /// - Culture changes require page reload to take effect fully
    /// - Components need to call NavigationManager.NavigateTo(uri, forceLoad: true)
    /// - This reloads the app with new culture applied
    ///
    /// Example usage in LanguageSwitcher component:
    /// await LocalizationService.ChangeCultureAsync("nl-NL");
    /// NavigationManager.NavigateTo(NavigationManager.Uri, forceLoad: true);
    ///
    /// Why page reload is needed:
    /// - Blazor components are already rendered with current culture
    /// - Resource strings are loaded at component initialization
    /// - Full reload ensures all strings use new culture
    /// </remarks>
    public async Task ChangeCultureAsync(string cultureName)
    {
        await SetCultureInternalAsync(cultureName, saveToStorage: true);
    }

    /// <summary>
    /// Internal method to set culture with optional localStorage save
    /// </summary>
    /// <param name="cultureName">Culture code to set</param>
    /// <param name="saveToStorage">Whether to save to localStorage</param>
    private async Task SetCultureInternalAsync(string cultureName, bool saveToStorage)
    {
        // Find culture in supported list (case-insensitive)
        var culture = SupportedCultures.FirstOrDefault(c =>
            c.Name.Equals(cultureName, StringComparison.OrdinalIgnoreCase));

        if (culture != null)
        {
            // Update internal culture
            _currentCulture = culture;

            // Update .NET culture settings
            // These affect resource loading and formatting
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            // Save to localStorage if requested
            if (saveToStorage)
            {
                try
                {
                    await _jsRuntime.InvokeVoidAsync(
                        "localStorage.setItem",
                        CULTURE_STORAGE_KEY,
                        cultureName
                    );
                }
                catch
                {
                    // If localStorage save fails, just continue
                    // The culture change still works for current session
                }
            }
        }
    }
}
