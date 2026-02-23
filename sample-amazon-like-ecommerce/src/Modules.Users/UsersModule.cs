namespace Modules.Users;

public sealed record User(Guid Id, string Name, string Email);
public sealed record CreateUserRequest(string Name, string Email);

public interface IUsersModule
{
    User Create(CreateUserRequest request);
    User? GetById(Guid userId);
    IReadOnlyCollection<User> GetAll();
}

public sealed class UsersModule : IUsersModule
{
    private readonly Dictionary<Guid, User> _users = new();

    public User Create(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("User name is required.");

        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
            throw new ArgumentException("A valid email is required.");

        var user = new User(Guid.NewGuid(), request.Name.Trim(), request.Email.Trim().ToLowerInvariant());
        _users[user.Id] = user;
        return user;
    }

    public User? GetById(Guid userId) => _users.TryGetValue(userId, out var user) ? user : null;

    public IReadOnlyCollection<User> GetAll() => _users.Values.ToList().AsReadOnly();
}
