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
        public IActionResult AddUser(AddUserCommandModel addUserCommandModel)
        {
            var res = mediator.Send(addUserCommandModel).Result;
            return Ok(res);
        }
    }
}
