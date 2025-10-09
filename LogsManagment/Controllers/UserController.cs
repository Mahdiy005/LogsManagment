using LogsManagment.Core.Enums;
using LogsManagment.Core.Features.Users.Commands.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogsManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator mediator;

        public UserController(IMediator _mediator)
        {
            mediator = _mediator;
        }
        [HttpPost("AddUser")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> AddUser([FromBody] AddUserCommandModel addUserCommandModel)
        {
            var res = await mediator.Send(addUserCommandModel);
            return Ok(res);
        }

        [HttpPost("Login")]
        public IActionResult Login(LoginUserCommandModel loginUserCommandModel)
        {
            var res = mediator.Send(loginUserCommandModel).Result;
            return Ok(res);
        }

        [HttpPost("AssignUserToLog")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> AssignUserToLog([FromBody] AssignUserToLogCommandModel assignUserToLogCommandModel)
        {
            var res = await mediator.Send(assignUserToLogCommandModel);
            return Ok(res);
        }
    }
}
