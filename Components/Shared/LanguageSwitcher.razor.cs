namespace FullstackApp.Components.Shared;

public partial class LanguageSwitcher
{
    /// <summary>
    /// Change application language/culture
    /// </summary>
    /// <param name="cultureName">Culture code (e.g., "en-US", "nl-NL")</param>
    /// <remarks>
    /// Process:
    /// 1. Call LocalizationService.ChangeCultureAsync() to update culture
    /// 2. Force page reload to apply changes across entire app
    ///
    /// Why page reload is needed:
    /// - Blazor components are already rendered with current culture
    /// - Resource strings are loaded at component initialization
    /// - Simply changing culture doesn't update existing components
    /// - Full reload ensures all strings use new culture
    ///
    /// forceLoad: true parameter:
    /// - Makes NavigationManager reload the page
    /// - Same as pressing F5 in browser
    /// - All components re-initialize with new culture
    ///
    /// Alternative without reload (more complex):
    /// - Store culture in browser storage
    /// - Read on app startup
    /// - All components subscribe to culture change events
    /// - Each component re-renders with new strings
    /// - More code, but no visible page reload
    /// </remarks>
    private async Task ChangeCulture(string cultureName)
    {
        // Update culture in localization service
        await Localization.ChangeCultureAsync(cultureName);

        // Force page reload to apply new culture
        // This is the simplest approach for Blazor WebAssembly
        // All components will re-initialize with new culture settings
        Navigation.NavigateTo(Navigation.Uri, forceLoad: true);
    }
}