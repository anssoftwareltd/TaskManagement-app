using FullstackApp.Models.Domain;
using FullstackApp.Models.Domain.Enums;
using FullstackApp.Models.DTOs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FullstackApp.Components.Shared;

public partial class UserDialog
{
    [CascadingParameter]
    IMudDialogInstance MudDialog { get; set; } = null!;

    /// <summary>
    /// User to edit (null for new user)
    /// </summary>
    [Parameter]
    public User? User { get; set; }

    private MudForm _form = null!;
    private bool _isValid;
    private UserDto _userDto = new();

    /// <summary>
    /// Populate form if editing existing user
    /// Set defaults for new user
    /// </summary>
    protected override void OnInitialized()
    {
        if (User != null)
        {
            // Editing existing user - populate form
            _userDto = new UserDto
            {
                Id = User.Id,
                Username = User.Username,
                Email = User.Email,
                FullName = User.FullName,
                Role = User.Role,
                IsActive = User.IsActive
            };
        }
        else
        {
            // New user - set defaults
            _userDto.Role = UserRole.User;
            _userDto.IsActive = true;
        }
    }

    /// <summary>
    /// Validate email format
    /// Returns error message if invalid, null if valid
    /// </summary>
    /// <remarks>
    /// Simple email validation
    /// Checks for @ symbol and domain
    /// Production should use more robust validation
    /// </remarks>
    private string? ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return "Email is required";

        if (!email.Contains("@") || !email.Contains("."))
            return "Please enter a valid email address";

        return null;
    }

    /// <summary>
    /// Save user (validate and close with result)
    /// </summary>
    private void Save()
    {
        // Dialog closes with UserDto
        // Parent component receives this and calls UserService
        MudDialog.Close(DialogResult.Ok(_userDto));
    }

    private void Cancel() => MudDialog.Cancel();
}