using UserService.Dtos;
using UserService.Models;
using UserService.Repositories;

namespace UserService.Services;

public class UsersService : IUsersService
{
    private readonly IUserRepository _userRepository;

    public UsersService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public IReadOnlyCollection<UserResponse> GetAll()
    {
        return _userRepository
            .GetAll()
            .Select(MapToResponse)
            .ToList();
    }

    public UserResponse GetById(int id)
    {
        var user = _userRepository.GetById(id);

        if (user is null)
        {
            throw new KeyNotFoundException("User not found");
        }

        return MapToResponse(user);
    }

    public UserResponse Create(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            throw new ArgumentException("Full name is required");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ArgumentException("Email is required");
        }

        var existingUser = _userRepository.GetByEmail(request.Email);

        if (existingUser is not null)
        {
            throw new InvalidOperationException("User with this email already exists");
        }

        var user = new User
        {
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email,
            Role = request.Role,
            Status = UserStatus.Active
        };

        var createdUser = _userRepository.Add(user);

        return MapToResponse(createdUser);
    }

    public UserResponse UpdateRole(int id, UpdateUserRoleRequest request)
    {
        var user = _userRepository.GetById(id);

        if (user is null)
        {
            throw new KeyNotFoundException("User not found");
        }

        user.Role = request.Role;

        _userRepository.Update(user);

        return MapToResponse(user);
    }

    public UserResponse UpdateStatus(int id, UpdateUserStatusRequest request)
    {
        var user = _userRepository.GetById(id);

        if (user is null)
        {
            throw new KeyNotFoundException("User not found");
        }

        user.Status = request.Status;

        _userRepository.Update(user);

        return MapToResponse(user);
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            Phone = user.Phone,
            Email = user.Email,
            Role = user.Role,
            Status = user.Status
        };
    }
}