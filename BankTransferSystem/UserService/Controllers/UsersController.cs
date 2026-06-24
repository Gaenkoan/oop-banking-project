using Microsoft.AspNetCore.Mvc;
using UserService.Dtos;
using UserService.Services;

namespace UserService.Controllers;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    private readonly IUsersService _usersService;

    public UsersController(IUsersService usersService)
    {
        _usersService = usersService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<UserResponse>> GetAll()
    {
        var users = _usersService.GetAll();

        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public ActionResult<UserResponse> GetById(int id)
    {
        try
        {
            var user = _usersService.GetById(id);

            return Ok(user);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                code = "USER_NOT_FOUND",
                message = exception.Message
            });
        }
    }

    [HttpPost]
    public ActionResult<UserResponse> Create(CreateUserRequest request)
    {
        try
        {
            var user = _usersService.Create(request);

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                code = "INVALID_USER_DATA",
                message = exception.Message
            });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                code = "USER_ALREADY_EXISTS",
                message = exception.Message
            });
        }
    }

    [HttpPatch("{id:int}/role")]
    public ActionResult<UserResponse> UpdateRole(
        int id,
        UpdateUserRoleRequest request)
    {
        try
        {
            var user = _usersService.UpdateRole(id, request);

            return Ok(user);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                code = "USER_NOT_FOUND",
                message = exception.Message
            });
        }
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<UserResponse> UpdateStatus(
        int id,
        UpdateUserStatusRequest request)
    {
        try
        {
            var user = _usersService.UpdateStatus(id, request);

            return Ok(user);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                code = "USER_NOT_FOUND",
                message = exception.Message
            });
        }
    }
}