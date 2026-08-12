using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

public static class UserValidation
{
    private static readonly EmailAddressAttribute EmailValidator = new();

    public static List<string> ValidateCreate(CreateUserRequest? request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("Request body is required.");
            return errors;
        }

        AddCommonValidationErrors(errors, request.Name, request.Email, request.Department);
        return errors;
    }

    public static List<string> ValidateUpdate(UpdateUserRequest? request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("Request body is required.");
            return errors;
        }

        AddCommonValidationErrors(errors, request.Name, request.Email, request.Department);
        return errors;
    }

    private static void AddCommonValidationErrors(List<string> errors, string? name, string? email, string? department)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add("Name is required.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            errors.Add("Email is required.");
        }
        else if (!EmailValidator.IsValid(email))
        {
            errors.Add("Email must be a valid email address.");
        }

        if (string.IsNullOrWhiteSpace(department))
        {
            errors.Add("Department is required.");
        }
    }
}
