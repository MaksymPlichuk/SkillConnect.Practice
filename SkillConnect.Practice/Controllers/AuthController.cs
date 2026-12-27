using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillConnect.Application.Common.Results;
using SkillConnect.Application.Features.Auth.Commands.Login;
using SkillConnect.Application.Features.Auth.Commands.Logout;
using SkillConnect.Application.Features.Auth.Commands.RefreshToken;
using SkillConnect.Application.Features.Auth.Commands.Register;
using SkillConnect.Application.Features.Auth.Queries;

namespace SkillConnect.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AuthController : ControllerBase
    {
        private readonly ISender _sender;
        public AuthController(ISender sender)
        {
            _sender = sender;
        }

        private IActionResult MapError<T>(Result<T> result)
        {
            var statusCode = result.Error switch
            {
                ErrorType.Validation => 400,
                ErrorType.Unauthorized => 401,
                ErrorType.Forbidden => 403,
                ErrorType.NotFound => 404,
                ErrorType.Conflict => 409,
                _ => 500
            };

            return Problem(statusCode: statusCode, detail: statusCode == 500 ? "Unexpected error.": result.Message);
        }


        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterCommand command, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(command, cancellationToken);

            return result.IsSuccess ? StatusCode(201, result.Payload) : MapError(result);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginCommand command, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(command, cancellationToken);

            return result.IsSuccess ? Ok(result.Payload) : MapError(result);
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshTokenCommand command, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(command, cancellationToken);

            return result.IsSuccess ? Ok(result.Payload) : MapError(result);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new LogoutCommand(), cancellationToken);

            return result.IsSuccess ? NoContent() : MapError(result);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me(CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetCurrentUserQuery(), cancellationToken);

            return result.IsSuccess ? Ok(result.Payload) : MapError(result);
        }


    }
}
