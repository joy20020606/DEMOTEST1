using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using System.Xml.Linq;
using RTWatchM_API.Services;
using Hanson.Common.Utils;
using Microsoft.AspNetCore.Identity.Data;
using System.Diagnostics.Contracts;


namespace RTWatchM_API.Controllers
{

    /// <summary>
    /// 有關  Account 的 API
    /// </summary>
    [Route("api/v1/account")]
    [Authorize]
    [Produces("application/json")]
    public class AccountController : Controller
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="AccountController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>
        public AccountController(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = _repositoryWrapper.Mapper;
        }


        ///// <summary>
        /////  取得所有會員資料
        ///// </summary>
        ///// <returns>回傳<see cref="AccountContract"/>清單</returns>
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[HttpGet]
        //public async Task<ActionResult<ResponseContract<List<AccountContract>>>> GetDataAsync()
        //{
        //    try
        //    {
        //        var values = await _repositoryWrapper.AccountRepoService.GetAllAsync();
        //        if (values.Any())
        //        {
        //            var data = _mapper.Map<List<AccountContract>>(values);
        //            var response = new ResponseContract<List<AccountContract>>(data);
        //            response.SetPagination(1, data.Count(), data.Count());
        //            return Ok(response);
        //        }
        //        return Ok(new ResponseContract<List<AccountContract>>(new List<AccountContract>()));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Warn(ex.Message);
        //        return this.ErrorResponse(StatusCodes.Status400BadRequest, ex.Message);
        //    }
        //}

        ///// <summary>
        ///// 新增會員內容
        ///// </summary>
        ///// <param name="value">提供要寫入的<see cref="AccountCreationContract"/>資料</param>
        ///// <returns>created</returns>
        //[AllowAnonymous]
        //[ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[HttpPost]
        //public async Task<ActionResult> CreateAsync([FromBody] AccountCreationContract value)
        //{
        //    if (ModelState.IsValidError(out List<string> errors))
        //    {
        //        var msg = string.Join(",", errors);
        //        return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
        //    }
        //    try
        //    {
        //        var record = await _repositoryWrapper.AccountRepoService.GetByIdAsync(value.Account.ToLower().ToMD5());
        //        if (record != null)
        //        {
        //            var msg = $"Account : {value.Account} 已存在";
        //            return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
        //        }

        //        var data = _mapper.Map<Account>(value);
        //        _repositoryWrapper.AccountRepoService.Create(data);
        //        var result = await _repositoryWrapper.AccountRepoService.SaveAsync();
        //        if (result)
        //            return Created(string.Empty, null);
        //        else
        //            return this.ErrorResponse(StatusCodes.Status400BadRequest, $"新增資料失敗");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Warn(ex.Message);
        //        return this.ErrorResponse(StatusCodes.Status400BadRequest, ex.Message);
        //    }
        //}









    }
}
