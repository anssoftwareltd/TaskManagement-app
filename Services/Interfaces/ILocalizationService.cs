using System.Globalization;

namespace FullstackApp.Services.Interfaces;

/// <summary>
/// Localization and culture management interface
/// Provides multi-language support throughout the application
/// Manages resource strings and culture switching
/// </summary>
/// <remarks>
/// This service handles:
/// - Loading localized strings from .resx resource files
/// - Managing current culture/language
/// - Switching between supported languages
/// - Providing list of available languages
///
/// Resource files are located in Resources/Localization/:
/// - Resources.resx (English - default)
/// - Resources.nl.resx (Dutch)
///
/// Add more .resx files to support additional languages
/// </remarks>
public interface ILocalizationService
{
    /// <summary>
    /// Get a localized string by key
    /// </summary>
    /// <param name="key">Resource key (e.g., "AppTitle", "Dashboard")</param>
    /// <returns>Localized string in current culture, or key itself if not found</returns>
    /// <remarks>
    /// Returns the key itself if no translation is found (graceful fallback)
    /// This prevents UI from showing errors when translations are missing
    ///
    /// Example:
    /// GetString("AppTitle")
    /// - Returns "Task Management System" in English
    /// - Returns "Taakbeheersysteem" in Dutch
    ///
    /// Use ResourceKeys constants for type safety:
    /// GetString(ResourceKeys.AppTitle)
    /// </remarks>
    string GetString(string key);

    /// <summary>
    /// Get the current culture/language
    /// </summary>
    /// <remarks>
    /// Returns CultureInfo object representing current language
    /// Example: new CultureInfo("en-US") for English
    ///          new CultureInfo("nl-NL") for Dutch
    ///
    /// Used to display current language in UI
    /// </remarks>
    CultureInfo CurrentCulture { get; }

    /// <summary>
    /// Initialize the localization service
    /// Loads saved culture from localStorage
    /// </summary>
    /// <returns>Task</returns>
    /// <remarks>
    /// This should be called from Program.cs after the app is built
    /// Loads the previously saved culture preference from localStorage
    /// If no saved preference exists, uses browser default culture
    /// </remarks>
    Task InitializeAsync();

    /// <summary>
    /// Change the application language/culture
    /// </summary>
    /// <param name="cultureName">Culture code (e.g., "en-US", "nl-NL")</param>
    /// <returns>Task</returns>
    /// <remarks>
    /// Updates current culture and reloads UI to reflect new language
    /// Culture name must be in SupportedCultures list
    /// Saves the preference to localStorage for persistence
    ///
    /// Example:
    /// await ChangeCultureAsync("nl-NL"); // Switch to Dutch
    ///
    /// Note: Blazor WebAssembly requires page reload for culture change
    /// Use NavigationManager.NavigateTo(uri, forceLoad: true)
    /// </remarks>
    Task ChangeCultureAsync(string cultureName);

    /// <summary>
    /// Get list of supported cultures/languages
    /// </summary>
    /// <remarks>
    /// Returns list of all languages the app supports
    /// Used to populate language selection dropdown
    ///
    /// Current supported languages:
    /// - en-US (English)
    /// - nl-NL (Dutch)
    ///
    /// To add more languages:
    /// 1. Create Resources.[culture].resx file
    /// 2. Add culture to SupportedCultures list in LocalizationService
    /// </remarks>
    List<CultureInfo> SupportedCultures { get; }
}
