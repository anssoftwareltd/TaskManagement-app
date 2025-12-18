using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FullstackApp.Components.Shared;

public partial class ConfirmDialog
{
    /// <summary>
    /// MudDialog instance provided by DialogService
    /// Used to close the dialog and return result
    /// </summary>
    /// <remarks>
    /// Cascading parameter automatically set by MudBlazor
    /// Don't need to pass this manually
    /// </remarks>
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = null!;

    /// <summary>
    /// Confirmation message to display
    /// Passed when dialog is opened
    /// </summary>
    /// <remarks>
    /// Example messages:
    /// - "Are you sure you want to delete this task?"
    /// - "Delete user 'John Doe'? This cannot be undone."
    /// </remarks>
    [Parameter]
    public string ContentText { get; set; } = string.Empty;

    /// <summary>
    /// Confirm deletion - closes dialog with success result
    /// </summary>
    /// <remarks>
    /// Returns DialogResult.Ok(true)
    /// Parent can check: if (!result.Canceled) { delete(); }
    /// </remarks>
    private void Confirm() => MudDialog.Close(DialogResult.Ok(true));

    /// <summary>
    /// Cancel - closes dialog without action
    /// </summary>
    /// <remarks>
    /// Returns canceled result
    /// Parent can check: if (result.Canceled) { return; }
    /// </remarks>
    private void Cancel() => MudDialog.Cancel();
}