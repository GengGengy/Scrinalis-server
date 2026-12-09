using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Scrinalis.Application.Security;
using Scrinalis.Domain.Constants;
using Scrinalis.Domain.Exceptions;
using Scrinalis.Domain.Helper;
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

        [HttpPost("register_email")]
        public async Task SendRegisterEmail(string email)
            => await _authenticator.SendRegisterEmailAsync(email);

        [HttpPost("register")]
        public async Task Register([FromBody] RegisterModel registerModel)
        {

        }

        [HttpPost("issue")]
        public TokenModel Issue([FromBody] IssueModel loginModel)
            => _authenticator.Issue(loginModel);

        
    }
}
