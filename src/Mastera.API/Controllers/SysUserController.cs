using Mastera.Application.Common.Mediator;
using Mastera.Application.CQRS.Command;
using Mastera.Application.CQRS.Query;
using Mastera.Application.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mastera.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SysUserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SysUserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] LoginSysUsersQuery command , CancellationToken cancellationToken)
        {
            var result = await _mediator.SendQueryAsync<LoginSysUsersQuery , LoginResponseDTO>(command , cancellationToken);
            return Ok(result);
        }

        [HttpPost("createnewUser")]
        public async Task<IActionResult> CreateNewUser
            ([FromBody] SysUserCreationDTO sysUserCreationDTO,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new RegisterationSysUserCommand(sysUserCreationDTO);

            try
            {
                var result = await _mediator
                    .SendCommandAsync<RegisterationSysUserCommand, bool>(command, cancellationToken);

                if (!result)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "User registration failed."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "User created successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
