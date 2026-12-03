using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Scrinalis.Domain.Constants;
using Scrinalis.Domain.Exceptions;

namespace Scrinalis.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;

        public AuthController(ILogger<AuthController> logger)
        {
            logger = _logger;
        }

        [HttpPost("login")]
        public async Task<object> Login([FromBody] object obj)
        {
            throw new ScrinalisException(ErrorCodes.AccountDisabled, "账号被禁用");
        }

    }
}
