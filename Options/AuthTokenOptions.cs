namespace UserManagementAPI.Options;

public sealed class AuthTokenOptions
{
    public const string SectionName = "Authentication";

    public string ApiToken { get; set; } = "techhive-secret-token";
}
