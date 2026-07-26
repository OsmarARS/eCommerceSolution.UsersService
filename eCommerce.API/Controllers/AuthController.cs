using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers;

public class AuthController(IUsersService usersService) : BaseController
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest registerRequest)
    {
        if (registerRequest == null) return BadRequest("Invalid registration data");

        AuthenticationResponse? response = await usersService.Register(registerRequest);

        if (response == null || !response.Success) return BadRequest(response);

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest loginRequest)
    {
        if (loginRequest == null) return BadRequest("Invalid login data");

        AuthenticationResponse? response = await usersService.Login(loginRequest);

        if (response == null || !response.Success) return Unauthorized(response);

        return Ok(response);
    }
}
