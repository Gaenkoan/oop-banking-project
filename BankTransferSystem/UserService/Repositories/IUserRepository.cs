using UserService.Models;

namespace UserService.Repositories;

public interface IUserRepository
{
    IReadOnlyCollection<User> GetAll();

    User? GetById(int id);

    User? GetByEmail(string email);

    User Add(User user);

    void Update(User user);
}

