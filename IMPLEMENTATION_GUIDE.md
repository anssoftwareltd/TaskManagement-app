# Task Management System - Implementation Guide

## Table of Contents
1. [Overview](#overview)
2. [Architecture](#architecture)
3. [Folder Structure](#folder-structure)
4. [Getting Started](#getting-started)
5. [Features](#features)
6. [Adding New Features](#adding-new-features)
7. [Migration to REST API](#migration-to-rest-api)
8. [Known Limitations](#known-limitations)
9. [Testing Checklist](#testing-checklist)
10. [Troubleshooting](#troubleshooting)

---

## Overview

This is a full-featured **Task Management System** built with **Blazor WebAssembly .NET 9.0** and **MudBlazor 8.15.0**. The application demonstrates best practices for Blazor development including:

- ✅ Component lifecycle management
- ✅ Dependency injection with interface-based services
- ✅ State management with event-driven notifications
- ✅ Role-based access control (User vs Administrator)
- ✅ Mock authentication for development/testing
- ✅ Full CRUD operations for tasks and users
- ✅ Localization support (English and Dutch)
- ✅ Responsive design with MudBlazor
- ✅ Performance optimization with lazy loading and caching
- ✅ Memory leak prevention with proper disposal
- ✅ Comprehensive code documentation

**Current Data Storage**: JSON files (static data)
**Future Ready**: Designed for easy migration to REST API backend

---

## Architecture

### Design Patterns

#### 1. **Layered Architecture**
```
UI Layer (Pages/Components)
    ↓
Service Layer (Business Logic)
    ↓
Data Access Layer (JSON/Future API)
```

#### 2. **Dependency Injection**
All services are registered via interfaces, making the application testable and allowing easy replacement of implementations.

```csharp
// Example: Switching from JSON to API requires only changing DI registration
services.AddScoped<IDataService, JsonDataService>();  // Current
services.AddScoped<IDataService, ApiDataService>();   // Future
```

#### 3. **Observer Pattern (State Management)**
State classes raise `OnChange` events when data changes, allowing UI components to reactively update.

```csharp
// State class
public event Action? OnChange;
private void NotifyStateChanged() => OnChange?.Invoke();

// Component subscription
protected override void OnInitialized()
{
    AuthState.OnChange += StateHasChanged;
}

public void Dispose()
{
    AuthState.OnChange -= StateHasChanged;
}
```

#### 4. **Repository Pattern**
Services abstract data access, providing a clean API for CRUD operations regardless of underlying storage.

### Technology Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| **UI Framework** | Blazor WebAssembly .NET 9.0 | Client-side SPA |
| **Component Library** | MudBlazor 8.15.0 | Material Design UI components |
| **State Management** | Custom singleton services | Global state with events |
| **Data Storage** | JSON files (HttpClient) | Static data for development |
| **Authentication** | Mock service | Role switching for testing |
| **Localization** | .NET ResourceManager | Multi-language support |
| **Dependency Injection** | Built-in .NET DI | Service registration |

### Data Flow

```
User Action (Button Click)
    ↓
Component Event Handler (OnClick)
    ↓
Service Method (e.g., TaskService.CreateTaskAsync)
    ↓
Data Service (JsonDataService.SaveDataAsync)
    ↓
State Update & Event Notification
    ↓
UI Components Re-render (StateHasChanged)
```

---

## Folder Structure

```
fullstack-app/
│
├── Models/
│   ├── Domain/                         # Core business entities
│   │   ├── User.cs                     # User entity with authentication
│   │   ├── TaskItem.cs                 # Task with navigation properties
│   │   ├── Category.cs                 # Task categorization
│   │   └── Enums/
│   │       ├── Priority.cs             # Low, Medium, High
│   │       ├── TaskStatus.cs           # NotStarted, InProgress, etc.
│   │       └── UserRole.cs             # User, Administrator
│   └── DTOs/                           # Data Transfer Objects for APIs
│       ├── TaskDto.cs                  # Task create/update DTO
│       ├── UserDto.cs                  # User management DTO
│       └── AuthenticationDto.cs        # Login credentials DTO
│
├── Services/
│   ├── Interfaces/                     # Service contracts
│   │   ├── IDataService.cs            # Generic data access
│   │   ├── ITaskService.cs            # Task operations
│   │   ├── IUserService.cs            # User management
│   │   ├── IAuthenticationService.cs  # Authentication/authorization
│   │   └── ILocalizationService.cs    # Culture management
│   └── Implementation/                 # Service implementations
│       ├── JsonDataService.cs         # JSON file data access
│       ├── TaskService.cs             # Task business logic
│       ├── UserService.cs             # User CRUD operations
│       ├── MockAuthService.cs         # Mock authentication
│       └── LocalizationService.cs     # Resource string management
│
├── State/                              # Application state management
│   ├── AppState.cs                    # Global app state
│   └── AuthenticationState.cs         # Current user state
│
├── Pages/                              # Routable pages
│   ├── Dashboard.razor                # Home page with statistics
│   ├── Tasks/
│   │   └── TaskList.razor             # User task management
│   ├── Admin/
│   │   ├── AdminTaskList.razor        # All tasks (admin only)
│   │   └── UserManagement.razor       # User CRUD (admin only)
│   └── Auth/
│       └── Login.razor                # Mock login page
│
├── Components/
│   └── Shared/                        # Reusable components
│       ├── TaskDialog.razor           # Task create/edit modal
│       ├── UserDialog.razor           # User create/edit modal
│       ├── ConfirmDialog.razor        # Delete confirmation
│       ├── SearchBar.razor            # Search with debouncing
│       └── LanguageSwitcher.razor     # Culture selection
│
├── Layout/                             # Application layout
│   ├── MainLayout.razor               # MudBlazor app structure
│   └── NavMenu.razor                  # Role-based navigation
│
├── Resources/
│   └── Localization/                   # Multi-language resources
│       ├── Resources.resx             # English strings
│       ├── Resources.nl.resx          # Dutch translations
│       └── ResourceKeys.cs            # Strongly-typed keys
│
├── Extensions/
│   └── ServiceCollectionExtensions.cs # DI registration helper
│
├── wwwroot/
│   ├── sample-data/                   # Static JSON data
│   │   ├── users.json                 # 4 users (1 admin, 3 regular)
│   │   ├── tasks.json                 # Sample task data
│   │   └── categories.json            # 6 task categories
│   └── index.html                     # App entry point with MudBlazor CSS/JS
│
├── Program.cs                         # Application startup
├── _Imports.razor                     # Global using statements
└── IMPLEMENTATION_GUIDE.md            # This file
```

### Key File Purposes

#### **Models/Domain/**
Contains core business entities that represent the application's domain. These classes include:
- Full property definitions with XML documentation
- Navigation properties (e.g., `TaskItem.Category`, `TaskItem.AssignedTo`)
- Data annotations for validation

#### **Models/DTOs/**
Data Transfer Objects designed for API communication. DTOs exclude:
- Auto-generated fields (CreatedDate, LastModifiedDate)
- Navigation properties
- Internal IDs that shouldn't be exposed to clients

#### **Services/Implementation/**
Business logic layer that:
- Manages in-memory data caching
- Implements lazy loading
- Populates navigation properties (simulates Entity Framework joins)
- Provides search and filtering capabilities
- Handles CRUD operations with validation

#### **State/**
Singleton services that:
- Store global application state
- Raise `OnChange` events when state mutates
- Allow components to subscribe/unsubscribe reactively
- Prevent memory leaks with proper disposal patterns

#### **Components/Shared/**
Reusable UI components that:
- Accept parameters for customization
- Raise EventCallbacks for parent communication
- Include MudBlazor form validation
- Support both create and edit modes

---

## Getting Started

### Prerequisites

- **.NET 9.0 SDK** or later
- **Visual Studio 2022** (or Visual Studio Code with C# extension)
- **Web browser** (Chrome, Edge, Firefox)

### Running the Application

#### Option 1: Visual Studio 2022
1. Open `fullstack-app.sln`
2. Press **F5** or click **Run**
3. Application opens in browser at `https://localhost:7xxx`

#### Option 2: Command Line
```bash
cd fullstack-app
dotnet run
```

Then navigate to `https://localhost:7xxx` (check console for exact port).

### First Login

1. Navigate to `/login` (or click Login in nav menu)
2. Select a user to login as:
   - **Administrator** - Full access to all features
   - **John Doe** - Regular user with own tasks
   - **Jane Smith** - Regular user
   - **Bob Johnson** - Regular user
3. Click user to login (no password required - mock authentication)
4. Redirected to Dashboard

### Exploring Features

**As a Regular User:**
1. **Dashboard** - View statistics and recent tasks
2. **My Tasks** - Create, edit, delete your tasks
3. **Search/Filter** - Find tasks by name, status, priority
4. **Language** - Switch between English and Dutch

**As Administrator:**
1. All regular user features, plus:
2. **Administration > All Tasks** - Manage tasks from all users
3. **Administration > User Management** - Create, edit, delete users

---

## Features

### 1. Mock Authentication
**File**: `Services/Implementation/MockAuthService.cs`

- No passwords required (development/testing only)
- Role switching by selecting different users
- Session persists during browser session
- Raises `AuthenticationStateChanged` event on login/logout

**Usage in Components:**
```csharp
@inject AuthenticationState AuthState

private User? _currentUser;

protected override async Task OnInitializedAsync()
{
    _currentUser = await AuthState.GetCurrentUserAsync();
    AuthState.OnChange += StateHasChanged;
}

public void Dispose()
{
    AuthState.OnChange -= StateHasChanged;
}
```

### 2. Role-Based Access Control
**Implementation**: `Layout/NavMenu.razor`, Admin pages

**User Role (UserRole.User):**
- Access to Dashboard, My Tasks
- See only own tasks (created by or assigned to)
- Can create/edit/delete own tasks
- Cannot access Administration section

**Administrator Role (UserRole.Administrator):**
- All user permissions, plus:
- Access to All Tasks page (see all users' tasks)
- Access to User Management page
- Can create/edit/delete any user

**Example Access Check:**
```csharp
@if (!_isAdmin)
{
    <MudAlert Severity="Severity.Error">
        @Localization.GetString(ResourceKeys.AccessDenied)
    </MudAlert>
}
else
{
    @* Admin content *@
}

@code {
    private bool _isAdmin;

    protected override async Task OnInitializedAsync()
    {
        _isAdmin = await AuthState.IsAdminAsync();
    }
}
```

### 3. Task Management
**Files**: `Pages/Tasks/TaskList.razor`, `Components/Shared/TaskDialog.razor`

**CRUD Operations:**
- **Create**: Add Task button → TaskDialog (empty) → Save → TaskService.CreateTaskAsync
- **Read**: Table displays all user's tasks with navigation properties populated
- **Update**: Edit icon → TaskDialog (pre-filled) → Save → TaskService.UpdateTaskAsync
- **Delete**: Delete icon → ConfirmDialog → Confirm → TaskService.DeleteTaskAsync

**Task Properties:**
- Title (required)
- Description
- Priority (Low, Medium, High)
- Status (NotStarted, InProgress, Completed, OnHold, Cancelled)
- Category (6 predefined categories with colors)
- Assigned To (select from users)
- Due Date (with overdue highlighting)

**Search & Filter:**
- Search by title/description (debounced 300ms)
- Filter by status
- Filter by priority
- Combine filters

**Navigation Properties:**
Services populate related entities:
```csharp
// TaskService.cs
task.Category = _categories.FirstOrDefault(c => c.Id == task.CategoryId);
task.CreatedBy = users.FirstOrDefault(u => u.Id == task.CreatedByUserId);
task.AssignedTo = users.FirstOrDefault(u => u.Id == task.AssignedToUserId.Value);
```

### 4. User Management (Admin Only)
**File**: `Pages/Admin/UserManagement.razor`

- View all users in table
- Create new users (username, email, full name, role)
- Edit existing users
- Soft delete users (sets `IsActive = false`)
- Role assignment (User or Administrator)

### 5. Localization
**Files**: `Resources/Localization/`, `Services/Implementation/LocalizationService.cs`

**Supported Languages:**
- English (en-US) - Default
- Dutch (nl-NL) - Nederlands

**Usage in Components:**
```csharp
@inject ILocalizationService Localization

<MudText>@Localization.GetString(ResourceKeys.Dashboard)</MudText>
```

**Switching Languages:**
- Click language icon in app bar
- Select language from dropdown
- Page reloads with new culture applied

**Adding New Strings:**
1. Add key to `ResourceKeys.cs`:
   ```csharp
   public const string MyNewKey = "MyNewKey";
   ```
2. Add English string to `Resources.resx`:
   ```xml
   <data name="MyNewKey" xml:space="preserve">
       <value>My New Text</value>
   </data>
   ```
3. Add Dutch translation to `Resources.nl.resx`:
   ```xml
   <data name="MyNewKey" xml:space="preserve">
       <value>Mijn Nieuwe Tekst</value>
   </data>
   ```

### 6. Dashboard Statistics
**File**: `Pages/Dashboard.razor`

Displays real-time metrics:
- **Total Tasks** - Count of all user's tasks
- **In Progress Tasks** - Count of tasks with Status = InProgress
- **Completed Tasks** - Count of tasks with Status = Completed
- **Overdue Tasks** - Count of tasks where DueDate < Now and Status != Completed

**Recent Tasks Table:**
Shows 5 most recently modified tasks ordered by `LastModifiedDate` descending.

### 7. Responsive Design
All pages use MudBlazor's responsive grid system:
- **xs** (mobile): Single column layout
- **sm** (tablet): 2-column grids
- **md+** (desktop): Multi-column layouts, expanded tables

**Breakpoints:**
```razor
<MudItem xs="12" sm="6" md="3">
    @* Card content *@
</MudItem>
```

### 8. Performance Optimizations

**Lazy Loading:**
```csharp
private async Task EnsureDataLoadedAsync()
{
    if (!_users.Any())
    {
        _users = await _dataService.LoadDataAsync<User>("users.json");
    }
}
```
Data loads once on first access, then cached in-memory.

**Debounced Search:**
SearchBar component implements 300ms debounce to avoid excessive filtering during typing.

**Proper Disposal:**
All components that subscribe to events implement `IDisposable`:
```csharp
public void Dispose()
{
    AuthState.OnChange -= StateHasChanged;
}
```

---

## Adding New Features

### Example: Adding a "Comments" Feature to Tasks

#### Step 1: Update Domain Model
**File**: `Models/Domain/TaskItem.cs`

```csharp
/// <summary>
/// User comments on this task
/// </summary>
public List<TaskComment> Comments { get; set; } = new();
```

**Create new model**: `Models/Domain/TaskComment.cs`
```csharp
public class TaskComment
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }

    // Navigation properties
    public User? CreatedBy { get; set; }
}
```

#### Step 2: Update DTO
**File**: `Models/DTOs/TaskDto.cs`

```csharp
public List<TaskComment>? Comments { get; set; }
```

#### Step 3: Update Service Interface
**File**: `Services/Interfaces/ITaskService.cs`

```csharp
/// <summary>
/// Add comment to task
/// </summary>
Task AddCommentAsync(int taskId, TaskComment comment);

/// <summary>
/// Get comments for task
/// </summary>
Task<List<TaskComment>> GetCommentsAsync(int taskId);
```

#### Step 4: Implement Service Method
**File**: `Services/Implementation/TaskService.cs`

```csharp
public async Task AddCommentAsync(int taskId, TaskComment comment)
{
    await EnsureDataLoadedAsync();

    var task = _tasks.FirstOrDefault(t => t.Id == taskId);
    if (task == null) throw new InvalidOperationException("Task not found");

    comment.Id = task.Comments.Any()
        ? task.Comments.Max(c => c.Id) + 1
        : 1;
    comment.CreatedDate = DateTime.Now;

    task.Comments.Add(comment);
    await _dataService.SaveDataAsync("tasks.json", _tasks);
}
```

#### Step 5: Update UI Component
**File**: `Components/Shared/TaskDialog.razor`

Add comments section:
```razor
<MudText Typo="Typo.h6">Comments</MudText>
@foreach (var comment in Task?.Comments ?? new())
{
    <MudPaper Class="pa-2 mb-2">
        <MudText Typo="Typo.body2">
            <strong>@comment.CreatedBy?.FullName</strong> - @comment.CreatedDate.ToString("g")
        </MudText>
        <MudText>@comment.Text</MudText>
    </MudPaper>
}

<MudTextField @bind-Value="_newComment" Label="Add Comment" Lines="3" />
<MudButton OnClick="AddComment" Color="Color.Primary">Add Comment</MudButton>

@code {
    private string _newComment = string.Empty;

    private async Task AddComment()
    {
        if (string.IsNullOrWhiteSpace(_newComment)) return;

        var comment = new TaskComment
        {
            TaskId = Task!.Id,
            UserId = CurrentUserId,
            Text = _newComment
        };

        await TaskService.AddCommentAsync(Task.Id, comment);
        _newComment = string.Empty;
        await LoadTask(); // Reload to show new comment
    }
}
```

#### Step 6: Update Localization
Add resource keys and translations as shown in Localization section.

#### Step 7: Update JSON Data
**File**: `wwwroot/sample-data/tasks.json`

Add comments array to task objects:
```json
{
  "id": 1,
  "title": "Implement login page",
  "comments": [
    {
      "id": 1,
      "taskId": 1,
      "userId": 2,
      "text": "Working on this now",
      "createdDate": "2024-01-15T10:30:00"
    }
  ]
}
```

---

## Migration to REST API

The application is designed for easy migration to a REST API backend. All data access goes through `IDataService`, which can be swapped without changing business logic.

### Current Architecture (JSON Files)
```
Component → TaskService → JsonDataService → HttpClient.GetFromJsonAsync("sample-data/tasks.json")
```

### Future Architecture (REST API)
```
Component → TaskService → ApiDataService → HttpClient.GetFromJsonAsync("https://api.example.com/api/tasks")
```

### Step-by-Step Migration

#### 1. Create API Data Service
**File**: `Services/Implementation/ApiDataService.cs`

```csharp
public class ApiDataService : IDataService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public ApiDataService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;

        // Set base address from configuration
        _httpClient.BaseAddress = new Uri(_configuration["ApiBaseUrl"] ?? "https://localhost:5001");
    }

    public async Task<List<T>> LoadDataAsync<T>(string endpoint)
    {
        // Change from: sample-data/tasks.json
        // To: api/tasks
        var apiEndpoint = endpoint.Replace("sample-data/", "api/").Replace(".json", "");

        var response = await _httpClient.GetFromJsonAsync<List<T>>(apiEndpoint);
        return response ?? new List<T>();
    }

    public async Task SaveDataAsync<T>(string endpoint, List<T> data)
    {
        var apiEndpoint = endpoint.Replace("sample-data/", "api/").Replace(".json", "");
        await _httpClient.PostAsJsonAsync(apiEndpoint, data);
    }
}
```

#### 2. Update Service Registrations
**File**: `Extensions/ServiceCollectionExtensions.cs`

```csharp
public static IServiceCollection AddApplicationServices(this IServiceCollection services)
{
    // Comment out JSON service
    // services.AddScoped<IDataService, JsonDataService>();

    // Register API service instead
    services.AddScoped<IDataService, ApiDataService>();

    // All other services remain unchanged!
    services.AddScoped<ITaskService, TaskService>();
    services.AddScoped<IUserService, UserService>();
    // ...
}
```

#### 3. Update Configuration
**File**: `wwwroot/appsettings.json` (create if doesn't exist)

```json
{
  "ApiBaseUrl": "https://api.taskmanager.com"
}
```

#### 4. Replace Mock Authentication
**File**: `Services/Implementation/JwtAuthService.cs`

```csharp
public class JwtAuthService : IAuthenticationService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;

    public async Task<User?> LoginAsync(string username, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", new
        {
            Username = username,
            Password = password
        });

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<LoginResult>();
            await _localStorage.SetItemAsync("authToken", result.Token);

            // Decode JWT to get user info
            _currentUser = DecodeUserFromJwt(result.Token);
            OnAuthenticationStateChanged?.Invoke();

            return _currentUser;
        }

        return null;
    }
}
```

#### 5. Add HTTP Interceptor for JWT
**File**: `Services/Implementation/AuthorizationMessageHandler.cs`

```csharp
public class AuthorizationMessageHandler : DelegatingHandler
{
    private readonly ILocalStorageService _localStorage;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = await _localStorage.GetItemAsync<string>("authToken");

        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
```

Register in Program.cs:
```csharp
builder.Services.AddScoped<AuthorizationMessageHandler>();
builder.Services.AddHttpClient("API")
    .AddHttpMessageHandler<AuthorizationMessageHandler>();
```

### Expected API Endpoints

The backend API should provide these endpoints:

#### Tasks
- `GET /api/tasks` - Get all tasks
- `GET /api/tasks/{id}` - Get task by ID
- `GET /api/tasks/user/{userId}` - Get tasks for user
- `GET /api/tasks/assigned/{userId}` - Get tasks assigned to user
- `GET /api/tasks/search?term={searchTerm}&userId={userId}` - Search tasks
- `POST /api/tasks` - Create task (body: TaskDto)
- `PUT /api/tasks/{id}` - Update task (body: TaskDto)
- `DELETE /api/tasks/{id}` - Delete task

#### Users
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create user (body: UserDto)
- `PUT /api/users/{id}` - Update user (body: UserDto)
- `DELETE /api/users/{id}` - Delete user

#### Categories
- `GET /api/categories` - Get all categories

#### Authentication
- `POST /api/auth/login` - Login (body: { username, password })
- `POST /api/auth/logout` - Logout
- `GET /api/auth/me` - Get current user

### What Doesn't Need to Change

When migrating to API:
✅ **All page components** - No changes needed
✅ **All shared components** - No changes needed
✅ **TaskService, UserService** - No changes needed (use IDataService)
✅ **State management** - No changes needed
✅ **Localization** - No changes needed
✅ **Layout and navigation** - No changes needed
✅ **Domain models and DTOs** - Already designed for API serialization

Only these need changes:
- `IDataService` implementation (swap JsonDataService → ApiDataService)
- `IAuthenticationService` implementation (swap MockAuthService → JwtAuthService)
- DI registrations in `ServiceCollectionExtensions.cs`

---

## Known Limitations

### 1. Data Persistence
**Issue**: Blazor WebAssembly runs in browser sandbox and cannot write to server files.

**Current Behavior**:
- `JsonDataService.SaveDataAsync()` is a no-op (does nothing)
- All changes are in-memory only
- Refreshing browser resets all data to original JSON files

**Solutions**:
- **Short-term**: Accept limitation for development/demo
- **Medium-term**: Implement browser IndexedDB via JSInterop for client-side persistence
- **Long-term**: Migrate to REST API backend (recommended)

**Example IndexedDB Implementation**:
```csharp
// wwwroot/js/storage.js
window.storage = {
    set: async (key, value) => {
        const db = await openDB();
        await db.put('data', value, key);
    },
    get: async (key) => {
        const db = await openDB();
        return await db.get('data', key);
    }
};

// C# JSInterop
await JSRuntime.InvokeVoidAsync("storage.set", "tasks", tasks);
var tasks = await JSRuntime.InvokeAsync<List<TaskItem>>("storage.get", "tasks");
```

### 2. Authentication Security
**Issue**: Mock authentication has no real security.

**Current Behavior**:
- No passwords required
- No session timeout
- No protection against unauthorized access
- User selection visible to everyone

**Solution**: Migrate to real authentication (JWT, OAuth2, Identity Server) when adding backend API.

### 3. File Uploads
**Issue**: Cannot upload task attachments without backend storage.

**Solution**: Requires API backend with blob storage (Azure Blob, AWS S3, file system).

### 4. Real-time Updates
**Issue**: Changes made by one user aren't visible to other users in real-time.

**Solution**: Implement SignalR when backend API is added for live notifications.

### 5. Search Performance
**Issue**: Search runs client-side on all data, which could be slow with thousands of tasks.

**Current Behavior**: Acceptable for demo/small datasets (< 1000 records).

**Solution**: Server-side search with pagination when using REST API.

### 6. Offline Support
**Issue**: Application requires internet connection to load (loads from CDN).

**Solution**: Implement Progressive Web App (PWA) with service workers for offline caching.

---

## Testing Checklist

Use this checklist to verify all features work correctly:

### Authentication & Authorization

- [ ] **Login Page Loads**
  - Navigate to `/login`
  - See list of 4 users with roles

- [ ] **Login as Regular User**
  - Click "John Doe" (or Jane/Bob)
  - Redirected to Dashboard
  - Navigation menu shows: Dashboard, My Tasks
  - Navigation menu hides: Administration section

- [ ] **Login as Administrator**
  - Click "Administrator"
  - Redirected to Dashboard
  - Navigation menu shows: Dashboard, My Tasks, Administration (expandable)
  - Administration section contains: All Tasks, User Management

- [ ] **Logout**
  - Click user menu in app bar
  - Click Logout
  - Redirected to Login page
  - Navigation menu shows only Login

### Dashboard

- [ ] **Statistics Cards Display** (logged in as any user)
  - Total Tasks shows correct count
  - In Progress Tasks shows correct count
  - Completed Tasks shows correct count
  - Overdue Tasks shows correct count (tasks past due date, not completed)

- [ ] **Recent Tasks Table**
  - Shows up to 5 most recent tasks
  - Displays: Title, Status (colored chip), Priority (colored chip), Due Date
  - Tasks ordered by LastModifiedDate descending

- [ ] **View All Tasks Button**
  - Click "View All Tasks"
  - Navigates to `/tasks`

### My Tasks (Regular User)

- [ ] **Task List Displays**
  - Login as "John Doe"
  - Navigate to "My Tasks"
  - See tasks created by John or assigned to John
  - Table columns: Title, Category, Priority, Status, Due Date, Assigned To, Actions

- [ ] **Create Task**
  - Click "Add Task" button
  - Dialog opens with empty form
  - Fill in: Title (required), Description, Priority, Status, Category, Assigned To, Due Date
  - Click "Save"
  - Snackbar shows "Task created successfully"
  - New task appears in table
  - Task shows in Dashboard statistics

- [ ] **Edit Task**
  - Click edit icon on a task
  - Dialog opens with pre-filled data
  - Change some fields (e.g., Status to "In Progress")
  - Click "Save"
  - Snackbar shows "Task updated successfully"
  - Changes reflected in table

- [ ] **Delete Task**
  - Click delete icon on a task
  - Confirmation dialog appears with task title
  - Click "Delete"
  - Snackbar shows "Task deleted successfully"
  - Task removed from table
  - Dashboard statistics update

- [ ] **Search Tasks**
  - Type in search bar (e.g., "Implement")
  - Wait 300ms (debounce)
  - Table filters to matching tasks
  - Clear search
  - All tasks reappear

- [ ] **Filter by Status**
  - Select "In Progress" from Status dropdown
  - Click "Apply Filters"
  - Table shows only In Progress tasks
  - Clear filter
  - All tasks reappear

- [ ] **Filter by Priority**
  - Select "High" from Priority dropdown
  - Click "Apply Filters"
  - Table shows only High priority tasks

- [ ] **Combine Filters**
  - Select Status = "Not Started" and Priority = "Medium"
  - Click "Apply Filters"
  - Table shows only tasks matching both criteria

- [ ] **Overdue Task Highlighting**
  - Find task with DueDate in past and Status != "Completed"
  - Due Date displays in red color

- [ ] **Category Color Display**
  - Tasks show category chip with custom background color from categories.json

### All Tasks (Administrator)

- [ ] **Access Control**
  - Login as regular user (John Doe)
  - Manually navigate to `/admin/tasks`
  - See "Access Denied" error message

- [ ] **Admin Access**
  - Login as Administrator
  - Navigate to Administration > All Tasks
  - See ALL tasks from all users

- [ ] **Created By Column**
  - Table includes "Created By" column showing user full name
  - Verify tasks from different users are visible

- [ ] **Admin CRUD Operations**
  - Create task assigned to another user
  - Edit another user's task
  - Delete another user's task
  - All operations succeed with appropriate messages

### User Management (Administrator)

- [ ] **Access Control**
  - Login as regular user
  - Manually navigate to `/admin/users`
  - See "Access Denied" error message

- [ ] **User List**
  - Login as Administrator
  - Navigate to Administration > User Management
  - See all 4 users in table
  - Columns: Username, Full Name, Email, Role, Status, Actions

- [ ] **Create User**
  - Click "Add User" button
  - Fill in: Username, Email, Full Name, Role (User/Administrator), Is Active (toggle)
  - Click "Save"
  - Snackbar shows "User created successfully"
  - New user appears in table
  - Login page shows new user

- [ ] **Edit User**
  - Click edit icon on a user
  - Change fields (e.g., Full Name, Role)
  - Click "Save"
  - Snackbar shows "User updated successfully"
  - Changes reflected in table

- [ ] **Delete User (Soft Delete)**
  - Click delete icon on a user
  - Confirmation dialog appears
  - Click "Delete"
  - Snackbar shows "User deleted successfully"
  - User's "Status" changes to "Inactive" (not removed from table)
  - Verify user.IsActive = false in data

- [ ] **Role Display**
  - Administrator role shows red chip
  - User role shows primary blue chip

### Localization

- [ ] **Language Switcher Visible**
  - App bar shows language icon/button

- [ ] **Switch to Dutch**
  - Click language icon
  - Select "Nederlands"
  - Page reloads
  - All UI text displays in Dutch:
    - "Dashboard" → "Dashboard"
    - "My Tasks" → "Mijn Taken"
    - "Administration" → "Beheer"
    - "Add Task" → "Taak Toevoegen"
    - etc.

- [ ] **Switch Back to English**
  - Click language icon
  - Select "English"
  - Page reloads
  - All UI text displays in English

- [ ] **All Pages Localized**
  - Visit each page in both languages
  - Verify all buttons, labels, headers, messages are translated

### Responsive Design

- [ ] **Desktop View (>1280px)**
  - Dashboard statistics: 4 cards in a row
  - Tables: All columns visible
  - Drawer: Always open

- [ ] **Tablet View (600-1280px)**
  - Dashboard statistics: 2 cards per row
  - Tables: Responsive with DataLabel attributes
  - Drawer: Collapsible

- [ ] **Mobile View (<600px)**
  - Dashboard statistics: 1 card per row (stacked)
  - Tables: Vertical layout with DataLabels
  - Drawer: Overlay mode (opens over content)
  - All buttons and forms usable

### Performance & Memory

- [ ] **Initial Load Time**
  - Application loads in < 3 seconds on first visit
  - Subsequent loads faster (cached)

- [ ] **Navigation Speed**
  - Page transitions feel instant
  - No visible lag when switching routes

- [ ] **Memory Leaks Check**
  - Open Developer Tools > Memory
  - Navigate between pages multiple times
  - Take heap snapshot
  - Verify no excessive object retention
  - Check AuthState event listeners are disposed

- [ ] **Data Loading**
  - Loading indicators appear during data fetch
  - Tables show skeleton/spinner while loading

### Error Handling

- [ ] **Validation Errors**
  - Try to save task without Title (required field)
  - See validation error message
  - Cannot save until fixed

- [ ] **Form Validation**
  - Try to create user with invalid email format
  - See validation error

- [ ] **Empty States**
  - Create new user with no tasks
  - Login as that user
  - Dashboard shows 0 for all statistics
  - "My Tasks" shows empty table (not error)

### Edge Cases

- [ ] **Task Assignment to Self**
  - Create task assigned to yourself
  - Task appears in "My Tasks"
  - Task appears in both "Created By Me" and "Assigned To Me" queries

- [ ] **Due Date Scenarios**
  - Task with no due date: Shows "No Due Date"
  - Task due today: Shows date normally
  - Task overdue (past due, not completed): Shows in red
  - Task overdue but completed: Shows normally (not red)

- [ ] **Long Text Handling**
  - Create task with very long title (100+ characters)
  - Create task with very long description (1000+ characters)
  - UI displays without breaking layout

- [ ] **Special Characters**
  - Create task with title containing: `<script>alert('XSS')</script>`
  - Verify text is HTML-escaped (not executed as script)
  - Create task with emoji in title: "🚀 Launch feature"
  - Displays correctly

---

## Troubleshooting

### Issue: Application Won't Start

**Symptoms**: Error on `dotnet run` or Visual Studio won't launch

**Solutions**:
1. Verify .NET 9.0 SDK installed:
   ```bash
   dotnet --version
   ```
   Should show 9.0.x or later

2. Clean and rebuild:
   ```bash
   dotnet clean
   dotnet build
   ```

3. Check for compilation errors in Output window

4. Ensure all required packages installed:
   ```bash
   dotnet restore
   ```

### Issue: MudBlazor Components Not Rendering

**Symptoms**: Buttons, tables appear unstyled or invisible

**Solutions**:
1. Check `wwwroot/index.html` includes:
   ```html
   <link href="_content/MudBlazor/MudBlazor.min.css" rel="stylesheet" />
   <script src="_content/MudBlazor/MudBlazor.min.js"></script>
   ```

2. Verify `Program.cs` has:
   ```csharp
   builder.Services.AddMudServices();
   ```

3. Check browser console for 404 errors on MudBlazor files

4. Clear browser cache (Ctrl+Shift+Delete)

### Issue: Localization Not Working

**Symptoms**: All text shows as "{ResourceKey}" or empty strings

**Solutions**:
1. Verify resource files exist:
   - `Resources/Localization/Resources.resx`
   - `Resources/Localization/Resources.nl.resx`

2. Check resource files have Build Action = "Embedded Resource":
   - Right-click file > Properties > Build Action

3. Ensure `Program.cs` has:
   ```csharp
   builder.Services.AddLocalization();
   ```

4. Verify `ResourceKeys.cs` constants match resource file names

### Issue: Data Not Persisting

**Symptoms**: Changes disappear after browser refresh

**Expected Behavior**: This is a known limitation (see Known Limitations section).

**Temporary Solution**:
- Manually edit JSON files in `wwwroot/sample-data/` for permanent changes
- Or implement IndexedDB storage via JSInterop
- Or migrate to REST API backend

### Issue: "Access Denied" on Admin Pages

**Symptoms**: Can't access `/admin/tasks` or `/admin/users` even as admin

**Solutions**:
1. Verify you're logged in as "Administrator" user:
   - Check app bar shows "Administrator"

2. Check `AuthenticationState.IsAdminAsync()`:
   ```csharp
   var isAdmin = await AuthState.IsAdminAsync();
   Console.WriteLine($"Is Admin: {isAdmin}");
   ```

3. Verify `users.json` has admin user with `"role": 1`:
   ```json
   {"id": 1, "username": "admin", "role": 1, ...}
   ```

### Issue: Search Not Working

**Symptoms**: Typing in search bar doesn't filter tasks

**Solutions**:
1. Wait 300ms after typing (debounce delay)

2. Check browser console for JavaScript errors

3. Verify `SearchBar.razor` has EventCallback wired:
   ```razor
   <SearchBar OnSearchTriggered="SearchTasks" />
   ```

4. Ensure `SearchTasks` method exists in component:
   ```csharp
   private async Task SearchTasks(string searchTerm)
   {
       _filteredTasks = await TaskService.SearchTasksAsync(searchTerm, _currentUser!.Id);
   }
   ```

### Issue: Navigation Property is Null

**Symptoms**: `task.Category` or `task.AssignedTo` is null even though IDs are set

**Cause**: Navigation properties populated in service layer

**Solution**: Verify `TaskService.PopulateNavigationPropertiesAsync()` is called:
```csharp
private async Task LoadTasks()
{
    await EnsureDataLoadedAsync();
    await PopulateNavigationPropertiesAsync();  // Must be called!
}
```

### Issue: Event Subscription Memory Leak

**Symptoms**: Application gets slower over time, memory usage increases

**Cause**: Not unsubscribing from events

**Solution**: Implement `IDisposable` in components:
```csharp
@implements IDisposable

protected override void OnInitialized()
{
    AuthState.OnChange += StateHasChanged;
}

public void Dispose()
{
    AuthState.OnChange -= StateHasChanged;  // Critical!
}
```

### Issue: Dialog Not Closing After Save

**Symptoms**: TaskDialog or UserDialog stays open after clicking Save

**Solutions**:
1. Verify dialog has `MudDialogInstance` injected:
   ```csharp
   [CascadateParameter] MudDialogInstance MudDialog { get; set; } = null!;
   ```

2. Ensure Save button calls:
   ```csharp
   MudDialog.Close(DialogResult.Ok(taskDto));
   ```

3. Check parent page handles `DialogResult`:
   ```csharp
   var result = await dialog.Result;
   if (!result.Canceled) { /* handle save */ }
   ```

---

## Additional Resources

### MudBlazor Documentation
- **Official Docs**: https://mudblazor.com/
- **Components**: https://mudblazor.com/components/list
- **API Reference**: https://mudblazor.com/api/overview

### Blazor Documentation
- **Microsoft Docs**: https://docs.microsoft.com/aspnet/core/blazor/
- **Blazor WebAssembly**: https://docs.microsoft.com/aspnet/core/blazor/hosting-models#blazor-webassembly
- **Component Lifecycle**: https://docs.microsoft.com/aspnet/core/blazor/components/lifecycle

### .NET Localization
- **Resource Files**: https://docs.microsoft.com/dotnet/core/extensions/localization
- **Globalization**: https://docs.microsoft.com/dotnet/core/extensions/globalization-and-localization

### Dependency Injection
- **DI in Blazor**: https://docs.microsoft.com/aspnet/core/blazor/fundamentals/dependency-injection
- **Service Lifetimes**: https://docs.microsoft.com/dotnet/core/extensions/dependency-injection#service-lifetimes

---

## Project Statistics

- **Total Files Created**: 45+
- **Lines of Code**: ~8,000+
- **Components**: 5 shared components
- **Pages**: 5 routable pages
- **Services**: 5 service interfaces + 5 implementations
- **Models**: 6 domain entities + 3 DTOs + 3 enums
- **Localization**: 60+ resource strings × 2 languages
- **JSON Data**: 4 users, 8 tasks, 6 categories

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2024-01-15 | Initial implementation with all core features |

---

## License

This is a sample/demonstration application. Use freely for learning, reference, or as a starting point for your own projects.

---

## Support

For questions or issues with this implementation, refer to:
1. This guide's Troubleshooting section
2. MudBlazor documentation
3. Microsoft Blazor documentation
4. Source code comments (comprehensive XML documentation throughout)

---

**End of Implementation Guide**
