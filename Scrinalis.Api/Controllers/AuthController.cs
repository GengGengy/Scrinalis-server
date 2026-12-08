using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Scrinalis.Application.Security;
using Scrinalis.Domain.Constants;
using Scrinalis.Domain.Exceptions;
using Scrinalis.Domain.Security;
using System.ComponentModel.DataAnnotations;

namespace Scrinalis.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IAuthenticator _authenticator;

        public AuthController(ILogger<AuthController> logger, IAuthenticator authenticator)
        {
            _logger = logger;
            _authenticator = authenticator;
        }

        [HttpPost("issue")]
        public TokenModel Issue([FromBody] IssueModel loginModel)
            => _authenticator.Issue(loginModel);

        [Authorize]
        [HttpGet("test")]
        public UserClaims Test([FromServices] IUserContext userContext)
        {
            Console.WriteLine($"IsAuthenticated = {User.Identity?.IsAuthenticated}");
            Console.WriteLine($"Claims = {string.Join(", ", User.Claims.Select(c => $"{c.Type}={c.Value}"))}");
            return userContext.Current;
        }
    }
}
