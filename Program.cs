using UserManagementAPI.Middleware;
using UserManagementAPI.Models;
using UserManagementAPI.Options;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.Configure<AuthTokenOptions>(builder.Configuration.GetSection(AuthTokenOptions.SectionName));

var app = builder.Build();


app.UseHttpsRedirection();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<TokenAuthenticationMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
    .WithName("HealthCheck")
    .WithTags("System");

var users = app.MapGroup("/api/users")
    .WithTags("Users");

users.MapGet("", (IUserRepository userRepository) =>
{
    return Results.Ok(userRepository.GetAll());
})
.WithName("GetUsers");

users.MapGet("/{id:int}", (int id, IUserRepository userRepository) =>
{
    var user = userRepository.GetById(id);

    return user is null
        ? Results.NotFound(new { error = $"User with id {id} was not found." })
        : Results.Ok(user);
})
.WithName("GetUserById");

users.MapPost("", (CreateUserRequest request, IUserRepository userRepository) =>
{
    var validationErrors = UserValidation.ValidateCreate(request);
    if (validationErrors.Count > 0)
    {
        return Results.BadRequest(new { errors = validationErrors });
    }

    if (userRepository.EmailExists(request.Email))
    {
        return Results.Conflict(new { error = "A user with this email already exists." });
    }

    var createdUser = userRepository.Create(request);
    return Results.Created($"/api/users/{createdUser.Id}", createdUser);
})
.WithName("CreateUser");

users.MapPut("/{id:int}", (int id, UpdateUserRequest request, IUserRepository userRepository) =>
{
    var validationErrors = UserValidation.ValidateUpdate(request);
    if (validationErrors.Count > 0)
    {
        return Results.BadRequest(new { errors = validationErrors });
    }

    var existingUser = userRepository.GetById(id);
    if (existingUser is null)
    {
        return Results.NotFound(new { error = $"User with id {id} was not found." });
    }

    if (userRepository.EmailExists(request.Email, id))
    {
        return Results.Conflict(new { error = "A user with this email already exists." });
    }

    var updatedUser = userRepository.Update(id, request);
    return Results.Ok(updatedUser);
})
.WithName("UpdateUser");

users.MapDelete("/{id:int}", (int id, IUserRepository userRepository) =>
{
    var deleted = userRepository.Delete(id);

    return deleted
        ? Results.NoContent()
        : Results.NotFound(new { error = $"User with id {id} was not found." });
})
.WithName("DeleteUser");

users.MapGet("/error-test", () =>
{
    throw new InvalidOperationException("Test exception triggered for middleware validation.");
})
.WithName("TriggerUnhandledException");

app.Run();

