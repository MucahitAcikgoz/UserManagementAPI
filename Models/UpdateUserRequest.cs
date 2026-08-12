namespace UserManagementAPI.Models;

public sealed record UpdateUserRequest(
    string Name,
    string Email,
    string Department,
    bool IsActive);
