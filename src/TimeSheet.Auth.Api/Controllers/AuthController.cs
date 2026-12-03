
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeSheet.Application.Auth;
using TimeSheet.Application.Common.Exceptions;
using TimeSheet.Application.Requests.AuthRequests;
using TimeSheet.Application.Responses.AuthResponses;

namespace TimeSheet.Auth.Api.Controllers;


[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService AuthService;

    public AuthController(IAuthService authService)
    {
        AuthService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {

        return Ok(await AuthService.LoginAsync(request));

    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var userid = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await AuthService.ChangePasswordAsync(userid, request);

        return NoContent();

    }
}