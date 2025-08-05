namespace RTWatchM_API.Models
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using RTWatchM_API.Contracts;
    using System.Linq;
    using System.Security.Claims;


    /// <summary>
    /// 用於 API 權限管控
    /// </summary>
    public class ScopeAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        //TODO: 新增到其他專案
        internal const string TOKEN_SCOPE = "scope";
        private readonly string[] _requiredScopes;

        public ScopeAuthorizeAttribute(params string[] requiredScopes)
        {
            _requiredScopes = requiredScopes;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            if (!user.Identity.IsAuthenticated)
            {
                context.Result = new JsonResult(new ErrorContract(StatusCodes.Status401Unauthorized, "未驗證"))
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };

                return;
            }

            var scopeClaim = user.Claims.FirstOrDefault(c => c.Type == TOKEN_SCOPE)?.Value;
            if (string.IsNullOrEmpty(scopeClaim))
            {
                context.Result = new JsonResult(new ErrorContract(StatusCodes.Status403Forbidden, "無權限"))
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }

            var scopes = scopeClaim.Split(' ');
            if (!_requiredScopes.All(requiredScope => scopes.Contains(requiredScope)))
            {
                context.Result = new JsonResult(new ErrorContract(StatusCodes.Status403Forbidden, "無權限"))
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }
    }

}
