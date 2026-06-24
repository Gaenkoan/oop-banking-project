using UserService.Dtos;

namespace UserService.Services;

public interface IUsersService
{
    IReadOnlyCollection<UserResponse> GetAll();

    UserResponse GetById(int id);

    UserResponse Create(CreateUserRequest request);

    UserResponse UpdateRole(int id, UpdateUserRoleRequest request);

    UserResponse UpdateStatus(int id, UpdateUserStatusRequest request);
}