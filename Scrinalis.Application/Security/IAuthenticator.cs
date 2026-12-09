using Scrinalis.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scrinalis.Application.Security
{
    public interface IAuthenticator
    {
        TokenModel Issue(IssueModel loginModel);

        Task SendRegisterEmailAsync(string email);

        Task Register();
    }
}
