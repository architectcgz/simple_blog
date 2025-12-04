using Backend.Models.DTOs.User.Requests;
using Backend.Models.DTOs.User.Responses;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<LoginResponse>> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var response = await userService.RegisterAsync(request);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            var response = await userService.LoginAsync(request);
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpGet("{uuid}")]
    public async Task<ActionResult<UserResponse>> GetUser(string uuid)
    {
        var user = await userService.GetUserByUuidAsync(uuid);
        if (user == null)
        {
            return NotFound(new { message = "用户不存在" });
        }
        return Ok(user);
    }

    [HttpGet("username/{username}")]
    public async Task<ActionResult<UserResponse>> GetUserByUsername(string username)
    {
        var user = await userService.GetUserByUsernameAsync(username);
        if (user == null)
        {
            return NotFound(new { message = "用户不存在" });
        }
        return Ok(user);
    }

    [Authorize(Roles = "User")]
    [HttpPut("{uuid}")]
    public async Task<IActionResult> UpdateUser(string uuid, [FromBody] UpdateUserRequest request)
    {
        var userUuid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userUuid != uuid)
        {
            return Forbid();
        }

        try
        {
            await userService.UpdateUserAsync(uuid, request);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "User")]
    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> GetCurrentUser()
    {
        var userUuid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userUuid))
        {
            return Unauthorized();
        }

        var user = await userService.GetUserByUuidAsync(userUuid);
        if (user == null)
        {
            return NotFound(new { message = "用户不存在" });
        }
        return Ok(user);
    }
}
