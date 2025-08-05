using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Hanson.Common.Utils;
using RTWatchM_API.Services;
using RTWatchM_API.Models;
using RTWatchM_API.Contracts;
using Newtonsoft.Json.Linq;
using RTWatchM_API.Enums;



namespace RTWatchM_API.Controllers
{
    //TODO:是否啟動白名單
    //[ServiceFilter(typeof(IpWhitelistFilter))]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AutenticateController : Controller
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly IConfiguration _configuration;
        private readonly IRepositoryWrapper _repositoryWrapper;

        public AutenticateController(IConfiguration configuration, IRepositoryWrapper repositoryWrapper)
        {
            _configuration = configuration;
            _repositoryWrapper = repositoryWrapper;
        }

        [Microsoft.AspNetCore.Authorization.AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("token", Name = nameof(GenerateToken))]
        public async Task<ActionResult<ResponseContract<AuthContract>>> GenerateToken([FromBody] AuthenticateContract value)
        {
            try
            {
                var data = (await _repositoryWrapper.AccountRepoService.GetByCondtionAsync(x =>
                 x.Id == value.AccountId
                 && x.Password == value.Password.ToMD5())).Single();

                AuthContract result = await GetBearerTokenAsync(value.AccountId,GetScope(data.RoleId));
                return Ok(new ResponseContract<AuthContract>(result));
            }
            catch
            {
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "輸入的帳號密碼不正確");
            }
        }

        private Dictionary<Roles, string> _scopeDict = new Dictionary<Roles, string> {
            {Roles.Administrator,Scopes.GetManageScope() },
            {Roles.Manager,Scopes.GetManageScope()},
            {Roles.User,Scopes.GetUserScope()},
            {Roles.Device,Scopes.GetDeviceScope()}
        };


        private string GetScope(Roles role)
        {
            if (_scopeDict.ContainsKey(role))
                return _scopeDict[role];
            else
                return string.Empty;
        }

        [Microsoft.AspNetCore.Authorization.AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("refresh")]

        public async Task<ActionResult<ResponseContract<AuthContract>>> RefreshToken([FromBody] AuthenticateRefreshContract value)
        {
            //TODO: 新增到其他專案
            try
            {
                var data = (await _repositoryWrapper.RefreshTokenViewRepoService.GetByCondtionAsync(x =>
                 x.Token == value.RefreshToken && x.IsEnabled == 1)).Single();

                AuthContract result = await GetBearerTokenAsync(data.AccountId, GetScope(data.Role), data.Token);
                return Ok(new ResponseContract<AuthContract>(result));

            }
            catch
            {
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "RefreshToken無法使用");
            }
        }



        private async Task< AuthContract> GetBearerTokenAsync(string accountId,string scope,string refreshToken="")
        {

            var claims = new List<Claim>
                    {
                        new Claim(JwtRegisteredClaimNames.Sub,accountId),
                        new Claim(ScopeAuthorizeAttribute.TOKEN_SCOPE,scope)
                       
                    };

            var setting = Program.GetTokenSetting();
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(setting.Key));
            var signCredential = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var jwtToken = new JwtSecurityToken(
                 issuer: setting.Issuer,
                 audience: setting.Audience,
                 claims: claims,
                 expires: SystemTime.Now.Add(setting.ExpirationTime),
                 signingCredentials: signCredential
                 );
            var token = new JwtSecurityTokenHandler().WriteToken(jwtToken);
            if (string.IsNullOrEmpty(refreshToken))
                refreshToken = await GenerateRefreshTokenAsync(accountId,setting.RefreshTokenExpirationTime);
            return new AuthContract
            {
                Token = token,
                RefreshToken = refreshToken
            };
        }

        private async Task<string> GenerateRefreshTokenAsync(string account,TimeSpan expirationDay)
        {
            var token = Guid.NewGuid().ToString();
            var timestamp = DateTime.Now.ToUnixTimestamp();
            var value = new RefreshToken
            {
                AccountId = account,
                Token = token,
                StartTimestamp = DateTime.Now.ToUnixTimestamp(),
                ExpirationTimestamp = DateTime.Now.Add(expirationDay).ToUnixTimestamp(),
                CreateTimestamp = timestamp,
                UpdateTimestamp = timestamp
            };

            _repositoryWrapper.RefreshTokenRepoService.Create(value);
            await _repositoryWrapper.RefreshTokenRepoService.SaveAsync();

            return token;
        }

        [HttpGet("get-ip")]
        public IActionResult GetClientIp()
        {
            string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (string.IsNullOrEmpty(ipAddress))
            {
                var remoteIpAddress = HttpContext.Connection.RemoteIpAddress;

                if (remoteIpAddress != null && remoteIpAddress.IsIPv4MappedToIPv6)
                {
                    remoteIpAddress = remoteIpAddress.MapToIPv4();
                }

                ipAddress = remoteIpAddress?.ToString();
            }

            return Ok(new { Ip = ipAddress });
        }
    }
}