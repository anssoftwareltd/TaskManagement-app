namespace FullstackApp.Resources.Localization;

/// <summary>
/// Strongly-typed resource keys for localization
/// Provides compile-time safety and IntelliSense support
/// Prevents typos when accessing localized strings
/// </summary>
/// <remarks>
/// Usage:
/// Instead of: Localization.GetString("AppTitle")
/// Use: Localization.GetString(ResourceKeys.AppTitle)
///
/// Benefits:
/// - Compile-time checking (errors if key doesn't exist)
/// - IntelliSense/autocomplete in IDE
/// - Refactoring support (rename propagates everywhere)
/// - Easy to find all usages of a specific string
///
/// Maintenance:
/// - Add new constants when adding keys to Resources.resx
/// - Keep in sync with .resx files
/// - Use same name as resource key for consistency
/// </remarks>
public static class ResourceKeys
{
    // Application
    public const string AppTitle = nameof(AppTitle);
    public const string WelcomeBack = nameof(WelcomeBack);

    // Navigation
    public const string Dashboard = nameof(Dashboard);
    public const string MyTasks = nameof(MyTasks);
    public const string Administration = nameof(Administration);
    public const string AllTasks = nameof(AllTasks);
    public const string UserManagement = nameof(UserManagement);
    public const string SwitchUser = nameof(SwitchUser);
    public const string Logout = nameof(Logout);

    // Task Management
    public const string AddTask = nameof(AddTask);
    public const string EditTask = nameof(EditTask);
    public const string DeleteTask = nameof(DeleteTask);
    public const string TaskDetails = nameof(TaskDetails);

    // Task Properties
    public const string Title = nameof(Title);
    public const string Description = nameof(Description);
    public const string Priority = nameof(Priority);
    public const string Status = nameof(Status);
    public const string Category = nameof(Category);
    public const string DueDate = nameof(DueDate);
    public const string AssignedTo = nameof(AssignedTo);
    public const string CreatedBy = nameof(CreatedBy);
    public const string CreatedDate = nameof(CreatedDate);

    // Priority Levels
    public const string PriorityLow = nameof(PriorityLow);
    public const string PriorityMedium = nameof(PriorityMedium);
    public const string PriorityHigh = nameof(PriorityHigh);

    // Task Status
    public const string StatusNotStarted = nameof(StatusNotStarted);
    public const string StatusInProgress = nameof(StatusInProgress);
    public const string StatusCompleted = nameof(StatusCompleted);
    public const string StatusOnHold = nameof(StatusOnHold);
    public const string StatusCancelled = nameof(StatusCancelled);

    // Actions
    public const string Save = nameof(Save);
    public const string Cancel = nameof(Cancel);
    public const string Delete = nameof(Delete);
    public const string Edit = nameof(Edit);
    public const string Add = nameof(Add);
    public const string Search = nameof(Search);
    public const string Filter = nameof(Filter);
    public const string Clear = nameof(Clear);
    public const string Apply = nameof(Apply);

    // User Management
    public const string AddUser = nameof(AddUser);
    public const string EditUser = nameof(EditUser);
    public const string DeleteUser = nameof(DeleteUser);
    public const string Username = nameof(Username);
    public const string Email = nameof(Email);
    public const string FullName = nameof(FullName);
    public const string Role = nameof(Role);
    public const string Active = nameof(Active);
    public const string Inactive = nameof(Inactive);

    // Roles
    public const string RoleUser = nameof(RoleUser);
    public const string RoleAdministrator = nameof(RoleAdministrator);

    // Messages
    public const string ConfirmDelete = nameof(ConfirmDelete);
    public const string TaskCreatedSuccess = nameof(TaskCreatedSuccess);
    public const string TaskUpdatedSuccess = nameof(TaskUpdatedSuccess);
    public const string TaskDeletedSuccess = nameof(TaskDeletedSuccess);
    public const string UserCreatedSuccess = nameof(UserCreatedSuccess);
    public const string UserUpdatedSuccess = nameof(UserUpdatedSuccess);
    public const string UserDeletedSuccess = nameof(UserDeletedSuccess);
    public const string PleaseLogin = nameof(PleaseLogin);
    public const string AccessDenied = nameof(AccessDenied);
    public const string NoTasksFound = nameof(NoTasksFound);
    public const string Loading = nameof(Loading);

    // Statistics
    public const string TotalTasks = nameof(TotalTasks);
    public const string InProgressTasks = nameof(InProgressTasks);
    public const string CompletedTasks = nameof(CompletedTasks);
    public const string OverdueTasks = nameof(OverdueTasks);
    public const string RecentTasks = nameof(RecentTasks);

    // Other
    public const string ViewAllTasks = nameof(ViewAllTasks);
    public const string NoDueDate = nameof(NoDueDate);
    public const string Unassigned = nameof(Unassigned);
    public const string FilterByStatus = nameof(FilterByStatus);
    public const string FilterByPriority = nameof(FilterByPriority);
    public const string ApplyFilters = nameof(ApplyFilters);
    public const string MockAuthentication = nameof(MockAuthentication);
    public const string SelectUserToLogin = nameof(SelectUserToLogin);
    public const string Login = nameof(Login);
}
