using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace StreamingPlatform.Modules.Users;

public interface IUserModuleApi
{
    Task<UserDto?> GetByIdAsync(Guid userId, CancellationToken ct = default);
    Task<UserDto> RegisterAsync(RegisterUserRequest request, CancellationToken ct = default);
}

public sealed record RegisterUserRequest(string Email, string FullName);
public sealed record UserDto(Guid Id, string Email, string FullName);

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<UsersTableStorageOptions>(configuration.GetSection("Users"));
        services.AddSingleton(_ => new TableServiceClient(configuration["Users:TableConnectionString"]));
        services.AddSingleton<IUserModuleApi, UserModuleApi>();
        return services;
    }
}

public sealed class UsersTableStorageOptions
{
    public string TableConnectionString { get; init; } = string.Empty;
    public string TableName { get; init; } = "Users";
}

internal sealed class UserModuleApi : IUserModuleApi
{
    private static readonly Dictionary<Guid, UserDto> Users = new();

    public Task<UserDto?> GetByIdAsync(Guid userId, CancellationToken ct = default)
        => Task.FromResult(Users.TryGetValue(userId, out var user) ? user : null);

    public Task<UserDto> RegisterAsync(RegisterUserRequest request, CancellationToken ct = default)
    {
        var user = new UserDto(Guid.NewGuid(), request.Email, request.FullName);
        Users[user.Id] = user;
        return Task.FromResult(user);
    }
}

[ApiController]
[Route("api/users")]
public sealed class UsersController(IUserModuleApi userModuleApi) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterUserRequest request, CancellationToken ct)
        => Ok(await userModuleApi.RegisterAsync(request, ct));
}
