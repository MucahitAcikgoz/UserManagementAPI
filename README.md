# UserManagementAPI

ASP.NET Core Web API project for TechHive Solutions user management.

## Features

- CRUD endpoints for user records.
- Validation for required name, valid email, and required department.
- Consistent not found, conflict, validation, unauthorized, and internal server error responses.
- Token-based authentication middleware.
- Request and response logging middleware.
- Centralized error-handling middleware.

## Middleware Pipeline

The pipeline is configured in this order:

1. ErrorHandlingMiddleware
2. TokenAuthenticationMiddleware
3. RequestResponseLoggingMiddleware

## Authentication

Protected API endpoints require this header:

```http
Authorization: Bearer techhive-secret-token
```

The token is configured in `appsettings.json` under `Authentication:ApiToken`.

## Endpoints

- `GET /health`
- `GET /api/users`
- `GET /api/users/{id}`
- `POST /api/users`
- `PUT /api/users/{id}`
- `DELETE /api/users/{id}`
- `GET /api/users/error-test`

## Run

```powershell
dotnet run --project UserManagementAPI.csproj --launch-profile UserManagementAPI
```

Then use `UserManagementAPI.http` or Postman to test the endpoints.

## Microsoft Copilot Usage Notes

- Copilot helped scaffold the ASP.NET Core Web API structure and boilerplate setup.
- Copilot helped generate CRUD endpoint patterns for retrieving, creating, updating, and deleting users.
- Copilot helped identify missing validation, non-existent user handling, and unhandled exception risks.
- Copilot helped add validation, centralized error handling, request/response logging, and token authentication middleware.
- Copilot helped define test cases for valid tokens, invalid tokens, invalid input, missing users, and exception handling.

## Assignment Submission Checklist

- GitHub repository: Create a public repository from this project folder and submit the repository URL.
- CRUD endpoints: Implemented `GET`, `POST`, `PUT`, and `DELETE` endpoints under `/api/users`.
- Copilot debugging: Documented validation, missing user handling, exception handling, and middleware improvements.
- Validation: Added validation for required name, valid email, and required department.
- Middleware: Added centralized error handling, token authentication, and request/response logging middleware.

## Recommended GitHub Commit Message

```text
Initial commit
```
