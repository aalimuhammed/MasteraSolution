using Mastera.Application.Common.Mediator;
using Mastera.Application.CQRS.Command;
using Mastera.Application.CQRS.Query;
using Mastera.Application.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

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
        public async Task<ActionResult<LoginResponseDTO>> Login(
            [FromBody] LoginSysUsersQuery command ,
            CancellationToken cancellationToken)
        {
            try
            {

                var result = await _mediator.SendQueryAsync<LoginSysUsersQuery, LoginResponseDTO>(
                    command, cancellationToken);

                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }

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

        [AllowAnonymous]
        [HttpPost("forgotpassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDTO request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new ForgotPasswordCommand(request);
            try
            {
                var result = await _mediator.SendCommandAsync<ForgotPasswordCommand, bool>(command, cancellationToken);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPost("resetpassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDTO request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new ResetPasswordCommand(request);
            try
            {
                var result = await _mediator.SendCommandAsync<ResetPasswordCommand, bool>(command, cancellationToken);
                if (!result)
                    return BadRequest(new { success = false, message = "Invalid or expired token." });

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
