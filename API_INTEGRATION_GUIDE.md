# API Integration Guide

This guide explains how to use the API integration in your Blazor application.

## Overview

The application now supports two modes:
1. **Mock Mode**: Uses in-memory data (no backend required)
2. **API Mode**: Connects to your backend API at `https://localhost:7190`

## Switching Between Modes

Edit `Program.cs` to choose which mode to use:

### Mock Mode (Default)
```csharp
// Use mock services (no real backend required)
builder.Services.AddApplicationServices();

// Comment out or remove:
// builder.Services.AddApiServices(builder.Configuration);
```

### API Mode
```csharp
// Use real API services (requires backend API running)
builder.Services.AddApiServices(builder.Configuration);

// Comment out or remove:
// builder.Services.AddApplicationServices();
```

## Configuration

The API base URL is configured in `wwwroot/appsettings.json`:

```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:7190"
  }
}
```

To change the API URL, update this file. You can also create environment-specific configuration files:
- `wwwroot/appsettings.Development.json` (for development)
- `wwwroot/appsettings.Production.json` (for production)

## API Services

### Authentication (`ApiAuthenticationService`)

Handles user authentication with JWT tokens:

**Features:**
- Email/password login
- User registration
- JWT token storage in localStorage
- Automatic token inclusion in API requests
- Persistent login sessions

**Methods:**
- `LoginAsync(email, password)` - Login with credentials
- `RegisterAsync(request)` - Register a new user
- `LogoutAsync()` - Clear authentication and remove token
- `GetCurrentUserAsync()` - Get currently logged-in user
- `IsInRoleAsync(role)` - Check user's role

### Task Service (`ApiTaskService`)

Manages tasks via API endpoints:

**Endpoints:**
- `GET /api/Tasks` - Get all tasks
- `GET /api/Tasks/{id}` - Get task by ID
- `POST /api/Tasks` - Create new task
- `PUT /api/Tasks/{id}` - Update task
- `DELETE /api/Tasks/{id}` - Delete task (soft delete)

**Features:**
- Automatic filtering based on user permissions
- Search functionality
- Task assignment
- Status and priority management

### User Service (`ApiUserService`)

Manages users via API endpoints (Admin only):

**Endpoints:**
- `GET /api/Users` - Get all users
- `GET /api/Users/{id}` - Get user by ID
- `POST /api/Users` - Create new user
- `PUT /api/Users/{id}` - Update user
- `DELETE /api/Users/{id}` - Delete user (soft delete)

## Authentication Flow

### Registration
1. User fills out registration form at `/register`
2. App calls `POST /api/Auth/register`
3. API returns user details and JWT token
4. Token is stored in localStorage
5. User is automatically logged in and redirected to dashboard

### Login
1. User enters email/password at `/login`
2. App calls `POST /api/Auth/login`
3. API validates credentials and returns JWT token
4. Token is stored in localStorage
5. User is redirected to dashboard

### Logout
1. User clicks logout
2. Token is removed from localStorage
3. HTTP client authorization header is cleared
4. User is redirected to login page

### Persistent Sessions
- On app startup, the authentication service checks for stored token
- If valid token exists, user is automatically logged in
- Token is automatically included in all API requests via `JwtAuthorizationHandler`

## Data Models

### API DTOs

Located in `Models/DTOs/Api/`:

**Authentication:**
- `LoginRequest` - Email and password
- `RegisterRequest` - User registration data
- `AuthResponse` - Login/register response with token

**Tasks:**
- `TaskRequest` - Create/update task
- `TaskResponse` - Task data from API

**Users:**
- `CreateUserRequest` - Create user (admin)
- `UpdateUserRequest` - Update user (admin)
- `UserResponse` - User data from API

### Domain Models

Located in `Models/Domain/`:
- `User` - User entity
- `TaskItem` - Task entity
- `Category` - Task category
- Enums: `Priority`, `TaskStatus`, `UserRole`

## Security

### JWT Token Management
- Tokens are stored in browser's localStorage
- Tokens are automatically attached to all API requests
- Token key: `authToken`
- User data key: `currentUser`

### Authorization
- User role is included in JWT token
- Admin-only pages check `IsInRoleAsync(UserRole.Administrator)`
- API enforces authorization server-side

## Testing the Integration

### Prerequisites
1. Backend API must be running at `https://localhost:7190`
2. API must accept CORS requests from Blazor app

### Testing Steps

1. **Start the Backend API**
   - Make sure your Task Management API is running
   - Verify it's accessible at `https://localhost:7190`
   - Check Swagger UI at `https://localhost:7190/swagger`

2. **Configure Blazor App**
   - Edit `Program.cs` to use `AddApiServices()`
   - Verify `appsettings.json` has correct API URL

3. **Test Registration**
   - Navigate to `/register`
   - Create a new account
   - Verify you're logged in after registration

4. **Test Login**
   - Logout
   - Navigate to `/login`
   - Login with your credentials
   - Verify you're redirected to dashboard

5. **Test Task Management**
   - Create a new task
   - Edit existing tasks
   - Delete a task
   - Verify all operations work correctly

6. **Test User Management (Admin)**
   - Login as admin user
   - Navigate to user management
   - Create/edit/delete users
   - Verify operations work correctly

## Troubleshooting

### CORS Issues
If you get CORS errors, ensure your API has proper CORS configuration:

```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

app.UseCors();
```

### Authentication Issues
- Check browser console for errors
- Verify API is running and accessible
- Check localStorage for `authToken` key
- Verify token format in Network tab (should be `Bearer {token}`)

### API Connection Issues
- Verify API URL in `appsettings.json`
- Check API is running on the specified port
- Test API endpoints directly using Swagger or Postman
- Check for SSL certificate issues (use `--ignore-certificate-errors` for testing)

## Mapping Between API and Domain Models

### Status IDs
- 1 = NotStarted
- 2 = InProgress
- 3 = Completed
- 4 = Deleted (soft delete)

### Priority IDs
- 1 = Low
- 2 = Medium
- 3 = High
- 4 = Urgent

### Role Strings
- "Admin" = Administrator
- "User" = User

### Task Fields
- API `Name` → Domain `Title`
- API `TypeId` → Domain `CategoryId`
- API `TypeName` → Domain `CategoryName`
- API `CreatedBy` → Domain `CreatedByUserId`
- API `AssignedTo` → Domain `AssignedToUserId`

## Next Steps

1. Update categories endpoint when available in API
2. Implement token refresh mechanism
3. Add loading indicators for API calls
4. Implement error handling and retry logic
5. Add offline support with service workers
6. Implement caching for frequently accessed data

## Support

For issues or questions about the API integration, please refer to:
- API documentation at `/swagger`
- `IMPLEMENTATION_GUIDE.md` for architecture details
- Backend API source code
