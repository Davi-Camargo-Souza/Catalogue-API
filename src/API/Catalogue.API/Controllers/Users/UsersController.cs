using Catalogue.API.Controllers.Common;
using Catalogue.API.DTOs.Requests.User;
using Catalogue.Application.Cqrs.Commands.Users.CreateUser;
using Catalogue.Application.Cqrs.Views.Users.CreateUser;
using Microsoft.AspNetCore.Mvc;

namespace Catalogue.API.Controllers.Users;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : CommonController
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(CreateUserCommandResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        var command = new CreateUserCommand(request.Username, request.Email, request.Password);
        return await SendCommand(command);
    }
}