using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using FullstackApp;
using FullstackApp.Extensions;
using MudBlazor.Services;

// Create and configure WebAssembly host builder
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add root components
// App component is the root of the application (defined in App.razor)
builder.RootComponents.Add<App>("#app");
// HeadOutlet allows dynamic head content (page titles, meta tags)
builder.RootComponents.Add<HeadOutlet>("head::after");

// Add MudBlazor services
// Provides dialog, snackbar, and other MudBlazor UI services
// Must be called before using MudBlazor components
builder.Services.AddMudServices();

// Add localization support
// Enables resource file (.resx) loading for multi-language support
builder.Services.AddLocalization();

// Add application services
// OPTION 1: Use mock services (no real backend required)
// builder.Services.AddApplicationServices();

// OPTION 2: Use real API services (requires backend API running)
// Uncomment this line and comment out AddApplicationServices() above
builder.Services.AddApiServices(builder.Configuration);

// Build the application
var app = builder.Build();

// Initialize localization service to load saved culture from localStorage
// This must be done after the app is built so JSRuntime is available
var localizationService = app.Services.GetRequiredService<FullstackApp.Services.Interfaces.ILocalizationService>();
await localizationService.InitializeAsync();

// Initialize authentication service to restore user session from stored token
// Only needed when using API services
var authService = app.Services.GetRequiredService<FullstackApp.Services.Interfaces.IAuthenticationService>();
await authService.InitializeAsync();

// Run the application
await app.RunAsync();
