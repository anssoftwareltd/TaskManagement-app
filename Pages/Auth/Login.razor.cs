using MudBlazor;

namespace FullstackApp.Pages.Auth;

public partial class Login
{
    private MudForm? _form;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isLoading = false;
    private bool _passwordVisible = false;

    private InputType _passwordInputType => _passwordVisible ? InputType.Text : InputType.Password;
    private string _passwordIcon => _passwordVisible ? Icons.Material.Filled.Visibility : Icons.Material.Filled.VisibilityOff;

    /// <summary>
    /// Handle login form submission
    /// </summary>
    private async Task HandleLoginAsync()
    {
        _errorMessage = string.Empty;

        // Validate form
        if (_form == null)
            return;

        await _form.Validate();

        if (!_form.IsValid)
            return;

        // Basic validation
        if (string.IsNullOrWhiteSpace(_email) || string.IsNullOrWhiteSpace(_password))
        {
            _errorMessage = "Email and password are required";
            return;
        }

        _isLoading = true;
        StateHasChanged();

        try
        {
            // Call authentication service
            var (success, message) = await AuthService.LoginAsync(_email, _password);

            if (success)
            {
                Snackbar.Add("Login successful!", Severity.Success);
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
}