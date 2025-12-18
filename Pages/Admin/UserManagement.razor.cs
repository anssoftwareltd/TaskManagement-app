using FullstackApp.Components.Shared;
using FullstackApp.Models.Domain;
using FullstackApp.Models.DTOs;
using FullstackApp.Resources.Localization;
using MudBlazor;

namespace FullstackApp.Pages.Admin;

public partial class UserManagement
{
    private bool _isAdmin;
    private List<User> _users = new();
    private bool _loading = true;

    protected override async Task OnInitializedAsync()
    {
        _isAdmin = await AuthState.IsAdminAsync();

        if (_isAdmin)
        {
            await LoadUsers();
        }
    }

    /// <summary>
    /// Load all users
    /// </summary>
    private async Task LoadUsers()
    {
        _loading = true;
        _users = await UserService.GetAllUsersAsync();
        _loading = false;
    }

    /// <summary>
    /// Open dialog to add new user
    /// </summary>
    private async Task OpenAddUserDialog()
    {
        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Medium, FullWidth = true };
        var dialog = await DialogService.ShowAsync<UserDialog>(Localization.GetString(ResourceKeys.AddUser), options);
        var result = await dialog.Result;

        if (!result.Canceled && result.Data is UserDto userDto)
        {
            await UserService.CreateUserAsync(userDto);
            Snackbar.Add(Localization.GetString(ResourceKeys.UserCreatedSuccess), Severity.Success);
            await LoadUsers();
        }
    }

    /// <summary>
    /// Open dialog to edit existing user
    /// </summary>
    private async Task OpenEditUserDialog(User user)
    {
        var parameters = new DialogParameters { { "User", user } };
        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Medium, FullWidth = true };
        var dialog = await DialogService.ShowAsync<UserDialog>(Localization.GetString(ResourceKeys.EditUser), parameters, options);
        var result = await dialog.Result;

        if (!result.Canceled && result.Data is UserDto userDto)
        {
            await UserService.UpdateUserAsync(user.Id, userDto);
            Snackbar.Add(Localization.GetString(ResourceKeys.UserUpdatedSuccess), Severity.Success);
            await LoadUsers();
        }
    }

    /// <summary>
    /// Delete user with confirmation (soft delete)
    /// </summary>
    private async Task DeleteUser(User user)
    {
        var parameters = new DialogParameters
    {
        { "ContentText", $"{Localization.GetString(ResourceKeys.ConfirmDelete)} user '{user.FullName}'?" }
    };

        var dialog = await DialogService.ShowAsync<ConfirmDialog>(Localization.GetString(ResourceKeys.DeleteUser), parameters);
        var result = await dialog.Result;

        if (!result.Canceled)
        {
            await UserService.DeleteUserAsync(user.Id);
            Snackbar.Add(Localization.GetString(ResourceKeys.UserDeletedSuccess), Severity.Success);
            await LoadUsers();
        }
    }
}