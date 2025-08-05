using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using RTWatchM_API.Contracts;
using System.Net;

namespace RTWatchM_API.Models
{
    /// <summary>
    /// IP 白名單功能，依情況是否啟用
    /// <para>1- 在 ENV 中的 IP_WHITELIST 加上 ip 白名單</para> 
    /// <para>2- 在 program.cs 加上 builder.Services.AddScoped{IpWhitelistFilter}();</para> 
    /// <para>3- 要使用在 controller 上方加上 [ServiceFilter(typeof(IpWhitelistFilter))] 即可</para>
    /// </summary>
    public class IpWhitelistFilter : ActionFilterAttribute
    {
        public IpWhitelistFilter()
        {
        }

        private string GetRemoteIp(ActionExecutingContext context)
        {
            try
            {
                string ipAddress = context.HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()!;

                if (string.IsNullOrEmpty(ipAddress))
                {
                    var remoteIpAddress = context.HttpContext.Connection.RemoteIpAddress;
                    if (remoteIpAddress != null && remoteIpAddress.IsIPv4MappedToIPv6)
                    {
                        remoteIpAddress = remoteIpAddress.MapToIPv4();
                    }
                    ipAddress = remoteIpAddress.ToString();
                }
                return ipAddress ?? string.Empty;
            }
            catch { return string.Empty; }
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var ipMask = "/32";
            var whitlist = Program.GetIpWhitelist();
            var remoteIp = GetRemoteIp(context);
            var isAllowed = whitlist.Any(range =>
            {
                try
                {
                    var input = range;
                    if (!range.Contains('/'))
                        input += ipMask;
                    var network = IPNetwork2.Parse(input);
                    return network.Contains(IPAddress.Parse(remoteIp));
                }
                catch
                {
                    return false;
                }
            });

            if (!isAllowed)
            {
                context.Result = new JsonResult(new ErrorContract(StatusCodes.Status403Forbidden, "Forbidden: IP 未授權."))
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }

            base.OnActionExecuting(context);
        }
    }

}
