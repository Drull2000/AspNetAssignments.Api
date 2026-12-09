using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AspNetAssignments.Api.Features.User.Command.CreateUser;
using AspNetAssignments.Api.Features.User.Command.DeleteUser;
using AspNetAssignments.Api.Features.User.Query.GetAllUsers;
using AspNetAssignments.Api.Features.User.Query.GetUserById;

namespace AspNetAssignments.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : Controller
    {
        private readonly ISender _sender;

        public UserController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var users = await _sender.Send(new GetAllUsersQuery(), cancellationToken);
            return Ok(users);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var user = await _sender.Send(new GetUserByIdQuery(id), cancellationToken);
            return user is not null ? Ok(user) : NotFound();
        }
        [HttpPost("create-user")]
        public async Task<IActionResult> Create([FromBody] CreateUserCommand command,
            CancellationToken cancellationToken)
        {
            var userId = await _sender.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = userId }, new { Id = userId });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var delete = await _sender.Send(new DeleteUserCommand(id), cancellationToken);
            return delete ? NoContent() : NotFound();
        }
        

    }
}



