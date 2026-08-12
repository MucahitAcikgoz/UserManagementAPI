namespace UserManagementAPI.Models;

public sealed record CreateUserRequest(
    string Name,
    string Email,
    string Department,
    bool IsActive = true);
