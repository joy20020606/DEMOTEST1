using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RTWatchM_API.Contracts;
using RTWatchM_API.Services;
using Microsoft.AspNetCore.Authorization;
using RTWatchM_API.Models;
using RTWatchM_API.Utils;
using Newtonsoft.Json.Linq;

namespace RTWatchM_API.Controllers
{
    /// <summary>
    /// 有關 PiiRecord 的 API
    /// </summary>
    [Route("api/v1/pii")]
    [Produces("application/json")]
    [Authorize]
    public class PiiRecordController : Controller
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="PiiRecordController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>
        public PiiRecordController(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = repositoryWrapper.Mapper;
        }

        /// <summary>
        /// 取得特定ID的Pii資料
        /// </summary>
        /// <returns>回傳<see cref="PiiRecordContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.ReadPiiRecords)]
        [HttpGet("{groupNo}/cardId/{cardId}")]
        public async Task<ActionResult<IEnumerable<PiiRecordContract>>> GetPiiRecordByIdAsync(
            [FromRoute(Name = "groupNo")] string groupNo,
            [FromRoute(Name = "cardId")] string cardId)
        {
            try
            {
                var id = CommonUtils.GetHashId(cardId, groupNo);
                var data = await _repositoryWrapper.PiiRecordRepoService.GetByCondtionAsync(x => x.MemberId == id);
                var values = _mapper.Map<List<PiiRecordContract>>(data);
                return Ok(new ResponseContract<List<PiiRecordContract>>(values));

            }
            catch (Exception ex)
            {
                _logger.Warn(ex);
                return Ok(new ResponseContract<List<PiiRecordContract>>(new List<PiiRecordContract>()));
            }
        }

        /// <summary>
        /// 取得特定ID的 PII 狀態
        /// </summary>
        /// <returns>回傳<see cref="PiiRecordContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet("{groupNo}/cardId/{cardId}/status")]
        [ScopeAuthorize(Scopes.ReadPiiRecords)]
        public async Task<ActionResult<ResponseContract<bool>>> CheckPiiRecordStatusByIdAsync(
            [FromRoute(Name = "groupNo")] string groupNo,
            [FromRoute(Name = "cardId")] string cardId)
        {
            try
            {
                var id = CommonUtils.GetHashId(cardId, groupNo);
                var datas = await _repositoryWrapper.PiiRecordRepoService.GetByCondtionAsync(x => x.MemberId == id);
                if (datas.Count() == 0)
                    return Ok(new ResponseContract<bool>(false));
                else
                    return Ok(new ResponseContract<bool>(true));
            }
            catch
            {
                return Ok(new ResponseContract<bool>(false));
            }
        }

        /// <summary>
        /// 新增Pii Record 內容
        /// </summary>
        /// <param name="value">提供要寫入的<see cref="PiiRecordCreationContract"/>資料</param>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        [ScopeAuthorize(Scopes.CreatePiiRecords)]
        public async Task<ActionResult<ResponseContract<bool>>> CreateAsync([FromBody] PiiRecordCreationContract value)
        {
            if (ModelState.IsValidError(out List<string> errors))
            {
                var msg = string.Join(",", errors);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
            }
            try
            {
                var data = _mapper.Map<PiiRecord>(value);
                _repositoryWrapper.PiiRecordRepoService.Create(data);
                var result = await _repositoryWrapper.PiiRecordRepoService.SaveAsync();
                return Ok(new ResponseContract<bool>(result));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message, $"建立失敗 data:{value.ToJsonSerialize()}");
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "發生例外問題");
            }
        }

    }
}