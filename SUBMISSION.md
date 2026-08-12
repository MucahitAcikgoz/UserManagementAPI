# Assignment Submission Answers

## GitHub Repository

Create a public GitHub repository named `UserManagementAPI` and submit its URL for peer review.

## CRUD Endpoints

The project includes these user management endpoints:

- `GET /api/users`
- `GET /api/users/{id}`
- `POST /api/users`
- `PUT /api/users/{id}`
- `DELETE /api/users/{id}`

## Copilot Debugging

Copilot-assisted debugging improvements are documented in `README.md`. The project fixes common API issues by adding validation, safe not-found responses, centralized exception handling, and clearer test cases.

## Validation

The API validates user input before processing it:

- Name is required.
- Email is required and must be valid.
- Department is required.
- Duplicate email addresses are rejected.

## Middleware

The project includes middleware for:

- Centralized JSON error responses.
- Token-based authentication.
- Request and response logging.

The middleware pipeline order is:

1. `ErrorHandlingMiddleware`
2. `TokenAuthenticationMiddleware`
3. `RequestResponseLoggingMiddleware`

## Tested Scenarios

The API was tested with these scenarios:

- `GET /health` returns `200`.
- Valid token on `GET /api/users` returns `200`.
- Invalid token returns `401`.
- Invalid user input returns `400`.
- Missing user ID returns `404`.
- Test exception endpoint returns JSON `500`.
