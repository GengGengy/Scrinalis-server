using Scrinalis.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scrinalis.Application.Security
{
    public interface IUserContext
    {
        UserClaims Current { get; }
    }
}
