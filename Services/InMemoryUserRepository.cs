using System.Collections.Concurrent;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private int _nextId;

    public InMemoryUserRepository()
    {
        var createdAtUtc = DateTime.UtcNow;

        _users[1] = new User(1, "Aylin Demir", "aylin.demir@techhive.example", "HR", true, createdAtUtc, null);
        _users[2] = new User(2, "Jonas Becker", "jonas.becker@techhive.example", "IT", true, createdAtUtc, null);
        _nextId = 2;
    }

    public IReadOnlyCollection<User> GetAll()
    {
        return _users.Values
            .OrderBy(user => user.Id)
            .ToArray();
    }

    public User? GetById(int id)
    {
        return _users.TryGetValue(id, out var user) ? user : null;
    }

    public User Create(CreateUserRequest request)
    {
        var id = Interlocked.Increment(ref _nextId);
        var user = new User(
            id,
            request.Name.Trim(),
            NormalizeEmail(request.Email),
            request.Department.Trim(),
            request.IsActive,
            DateTime.UtcNow,
            null);

        _users[id] = user;
        return user;
    }

    public User? Update(int id, UpdateUserRequest request)
    {
        if (!_users.TryGetValue(id, out var existingUser))
        {
            return null;
        }

        var updatedUser = existingUser with
        {
            Name = request.Name.Trim(),
            Email = NormalizeEmail(request.Email),
            Department = request.Department.Trim(),
            IsActive = request.IsActive,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _users[id] = updatedUser;
        return updatedUser;
    }

    public bool Delete(int id)
    {
        return _users.TryRemove(id, out _);
    }

    public bool EmailExists(string? email, int? ignoredUserId = null)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        var normalizedEmail = NormalizeEmail(email);

        return _users.Values.Any(user =>
            user.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase)
            && user.Id != ignoredUserId);
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
