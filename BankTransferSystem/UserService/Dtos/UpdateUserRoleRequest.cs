using UserService.Models;

namespace UserService.Dtos;

public class UpdateUserRoleRequest
{
    public UserRole Role { get; set; }
}