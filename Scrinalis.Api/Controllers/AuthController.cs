using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Scrinalis.Domain.Constants;
using Scrinalis.Domain.Exceptions;
using System.ComponentModel.DataAnnotations;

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
        public async Task Login()
        {
        }

    }
}
