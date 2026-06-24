using UserService.Models;

namespace UserService.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users = new()
    {
        new User
        {
            Id = 1,
            FullName = "Ivan Ivanov",
            Phone = "+79990000001",
            Email = "ivan@example.com",
            Role = UserRole.Client,
            Status = UserStatus.Active
        },
        new User
        {
            Id = 2,
            FullName = "Bank Employee",
            Phone = "+79990000002",
            Email = "employee@example.com",
            Role = UserRole.Employee,
            Status = UserStatus.Active
        }
    };

    private int _nextId = 3;

    public IReadOnlyCollection<User> GetAll()
    {
        return _users;
    }

    public User? GetById(int id)
    {
        return _users.FirstOrDefault(user => user.Id == id);
    }

    public User? GetByEmail(string email)
    {
        return _users.FirstOrDefault(user =>
            user.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public User Add(User user)
    {
        user.Id = _nextId++;
        _users.Add(user);

        return user;
    }

    public void Update(User user)
    {
        var index = _users.FindIndex(existingUser => existingUser.Id == user.Id);

        if (index >= 0)
        {
            _users[index] = user;
        }
    }
}