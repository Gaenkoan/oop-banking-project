using UserService.Models;

namespace UserService.Dtos;

public class UpdateUserStatusRequest
{
    public UserStatus Status { get; set; }
}