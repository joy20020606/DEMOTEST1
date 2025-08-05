using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RTWatchM_API.Contracts;
using RTWatchM_API.Services;
using System.Net;
using RTWatchM_API.Enums;
using Microsoft.AspNetCore.Authorization;
using RTWatchM_API.Models;
using RTWatchM_API.Utils;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace RTWatchM_API.Controllers
{
    /// <summary>
    /// 有關 VitalSignLimit 的 API
    /// </summary>
    [Route("api/v1/vital_sign_limit")]
    [Produces("application/json")]
    [Authorize]
    public class VitalSignLimitController : Controller
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="VitalSignLimitController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>
        /// <param name="mapper">Auto mapper</param>
        public VitalSignLimitController(IRepositoryWrapper repositoryWrapper, IMapper mapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = mapper;
        }

        /// <summary>
        /// 取得所有生理資訊上下限數值資料
        /// </summary>
        /// <returns>回傳<see cref="MemberRecord"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ScopeAuthorize(Scopes.READ_VITAL_SIGN_LIMIT_RECORDS)]
        [HttpGet]
        public async Task<ActionResult<List<VitalSignLimitContract>>> GetAllAsync()
        {
            try
            {
                var data = await _repositoryWrapper.VitalSignLimitRecordRepoService.GetAllAsync();
                var values = _mapper.Map<List<VitalSignLimitContract>>(data).Take(Program.MAX_API_RETURN_LIMIT).ToList();
                return Ok(new ResponseContract<List<VitalSignLimitContract>>(values));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex);
                return Ok(new ResponseContract<List<VitalSignLimitContract>>(new List<VitalSignLimitContract>()));
            }
        }

        /// <summary>
        /// 取得使用者的生理資訊上下限數值資料
        /// </summary>
        /// <param name="cardId">使用者Card Id</param>
        /// <returns>回傳<see cref="VitalSignRecordContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.READ_VITAL_SIGN_LIMIT_RECORDS_BY_USER)]
        [HttpGet("{cardId}")]
        public async Task<ActionResult<ResponseContract<List<VitalSignLimitBaseContract>>>> GetByCardIdAsync(string cardId)
        {
            try
            {
                var data = (await _repositoryWrapper.VitalSignLimitRecordRepoService.GetAllAsync()).Where(x => x.CardId == cardId);
                if (data.Count() == 0)
                {
                    var defaultData = await _repositoryWrapper.VitalSignLimitTypeRepoService.GetAllAsync();
                    data = _mapper.Map<List<VitalSignLimitRecord>>(defaultData);
                }
                var values = _mapper.Map<List<VitalSignLimitBaseContract>>(data);
                return Ok(new ResponseContract<List<VitalSignLimitBaseContract>>(values));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return Ok(new ResponseContract<List<VitalSignLimitBaseContract>>(new List<VitalSignLimitBaseContract>()));
            }
        }

        /// <summary>
        /// 新增生理資訊上下限數值
        /// </summary>
        /// <param name="value">提供要寫入的<see cref="VitalSignLimitCreationContract"/>資料</param>
        /// <returns>傳回寫入的<see cref="ActionResult"/></returns>
        /// <response code="400">新增量測資料失敗</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ScopeAuthorize(Scopes.CREATE_VITAL_SIGN_LIMIT_RECORD)]
        [HttpPost]
        public async Task<ActionResult<ResponseContract<bool>>> CreateAsync([FromBody] VitalSignLimitCreationContract value)
        {
            if (ModelState.IsValidError(out List<string> errors))
            {
                var msg = string.Join(",", errors);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
            }
            try
            {
                var data = _mapper.Map<VitalSignLimitRecord>(value);
                _repositoryWrapper.VitalSignLimitRecordRepoService.Create(data);
                var result = await _repositoryWrapper.VitalSignLimitRecordRepoService.SaveAsync();
                if (result)
                {
                    return Ok(new ResponseContract<bool>(result));
                }
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "新增量測上下限資料失敗");
            }
            catch (Exception ex)
            {
                _logger.Warn(ex, $"新增生理資訊上下限數值失敗 data:{value.ToJsonSerialize()}");
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "新增量測上下限資料失敗");
            }
        }

        /// <summary>
        /// 更新生理資訊上下限數值
        /// </summary>
        /// <param name="value">提供要修改的<see cref="VitalSignLimitCreationContract"/>陣列資料</param>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ScopeAuthorize(Scopes.UPDATE_VITAL_SIGN_LIMIT_RECORD)]
        [HttpPut]
        public async Task<ActionResult<ResponseContract<bool>>> Modify([FromBody] List<VitalSignLimitCreationContract> value)
        {
            if (ModelState.IsValidError(out List<string> errors))
            {
                var msg = string.Join(",", errors);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
            }
            try
            {
                foreach (var item in value)
                {
                    var data = _mapper.Map<VitalSignLimitRecord>(item);
                    _repositoryWrapper.VitalSignLimitRecordRepoService.Update(data);
                }
                var result = await _repositoryWrapper.VitalSignLimitRecordRepoService.SaveAsync();
                if (result)
                {
                    return Ok(new ResponseContract<bool>(result));
                }
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "更新失敗");
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message, $"更新失敗 data:{value.ToJsonSerialize()}");
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "更新失敗");
            }
        }

        /// <summary>
        /// 刪除指定生理資訊上下限數值
        /// </summary>
        /// <param name="id">指定生理資訊Id </param>
        /// <returns>傳回執行結果</returns>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ScopeAuthorize(Scopes.DELETE_VITAL_SIGN_LIMIT_RECORD)]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync([FromRoute(Name = "id")] string id)
        {
            try
            {
                var value = await _repositoryWrapper.VitalSignLimitRecordRepoService.GetByIdAsync(id);
                if (value == null)
                {
                    var msg = $"{id} 不存在";
                    _logger.Warn(new ArgumentNullException(msg));
                    return this.ErrorResponse(StatusCodes.Status404NotFound, msg);
                }
                _repositoryWrapper.VitalSignLimitRecordRepoService.Delete(value);
                var result = await _repositoryWrapper.VitalSignLimitRecordRepoService.SaveAsync();
                if (result)
                    return NoContent();
            }
            catch (Exception ex)
            {
                _logger.Warn(ex);
            }
            return this.ErrorResponse(StatusCodes.Status400BadRequest, $"刪除失敗");
        }
    }
}