using FullstackApp.Models.DTOs.Api;
using MudBlazor;

namespace FullstackApp.Pages.Auth;

public partial class Register
{
    private MudForm? _form;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _email = string.Empty;
    private string _phoneNumber = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isLoading = false;
    private bool _passwordVisible = false;
    private bool _confirmPasswordVisible = false;

    private InputType _passwordInputType => _passwordVisible ? InputType.Text : InputType.Password;
    private string _passwordIcon => _passwordVisible ? Icons.Material.Filled.Visibility : Icons.Material.Filled.VisibilityOff;

    private InputType _confirmPasswordInputType => _confirmPasswordVisible ? InputType.Text : InputType.Password;
    private string _confirmPasswordIcon => _confirmPasswordVisible ? Icons.Material.Filled.Visibility : Icons.Material.Filled.VisibilityOff;

    /// <summary>
    /// Handle registration form submission
    /// </summary>
    private async Task HandleRegisterAsync()
    {
        _errorMessage = string.Empty;

        // Validate form
        if (_form == null)
            return;

        await _form.Validate();

        if (!_form.IsValid)
            return;

        // Basic validation
        if (string.IsNullOrWhiteSpace(_firstName) ||
            string.IsNullOrWhiteSpace(_lastName) ||
            string.IsNullOrWhiteSpace(_email) ||
            string.IsNullOrWhiteSpace(_password))
        {
            _errorMessage = "First name, last name, email, and password are required";
            return;
        }

        // Password match validation
        if (_password != _confirmPassword)
        {
            _errorMessage = "Passwords do not match";
            return;
        }

        // Password strength validation
        if (_password.Length < 6)
        {
            _errorMessage = "Password must be at least 6 characters long";
            return;
        }

        _isLoading = true;
        StateHasChanged();

        try
        {
            // Create registration request
            var request = new RegisterRequest
            {
                FirstName = _firstName,
                LastName = _lastName,
                Email = _email,
                PhoneNumber = _phoneNumber,
                Password = _password,
                IsAdmin = false
            };

            // Call authentication service
            var (success, message) = await AuthService.RegisterAsync(request);

            if (success)
            {
                Snackbar.Add("Registration successful! You are now logged in.", Severity.Success);
                Navigation.NavigateTo("/");
            }
            else
            {
                _errorMessage = message;
                Snackbar.Add(message, Severity.Error);
            }
        }
        catch (Exception ex)
        {
            _errorMessage = $"An error occurred: {ex.Message}";
            Snackbar.Add(_errorMessage, Severity.Error);
        }
        finally
        {
            _isLoading = false;
            StateHasChanged();
        }
    }

    /// <summary>
    /// Toggle password visibility
    /// </summary>
    private void TogglePasswordVisibility()
    {
        _passwordVisible = !_passwordVisible;
    }

    /// <summary>
    /// Toggle confirm password visibility
    /// </summary>
    private void ToggleConfirmPasswordVisibility()
    {
        _confirmPasswordVisible = !_confirmPasswordVisible;
    }
}
