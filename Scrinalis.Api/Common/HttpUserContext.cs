using Scrinalis.Application.Security;
using Scrinalis.Domain.Expand;
using Scrinalis.Domain.Security;

namespace Scrinalis.Api.Common
{
    public sealed class HttpUserContext : IUserContext
    {
        private readonly IHttpContextAccessor _accessor;
        private UserClaims? _cached;

        public HttpUserContext(IHttpContextAccessor accessor) => _accessor = accessor;

        public UserClaims Current =>
            _cached ??= _accessor.HttpContext?.User is { Identity.IsAuthenticated: true } p
                ? p.FromClaims()
                : new UserClaims();
    }
}
