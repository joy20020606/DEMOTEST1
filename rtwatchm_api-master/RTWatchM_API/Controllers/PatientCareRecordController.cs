using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.AspNetCore.Mvc;
using RTWatchM_API.Contracts;
using RTWatchM_API.Services;
using Microsoft.AspNetCore.Authorization;
using RTWatchM_API.Models;


namespace RTWatchM_API.Controllers
{
    /// <summary>
    /// 有關 PatientCareRecord 的 API
    /// </summary>
    [Route("api/v1/care-record")]
    [Produces("application/json")]
    [Authorize]
    public class PatientCareRecordController : Controller
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="PatientCareRecordController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>
        /// <param name="mapper">Auto mapper</param>
        public PatientCareRecordController(IRepositoryWrapper repositoryWrapper, IMapper mapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = mapper;
        }

        /// <summary>
        /// 取得使用者在時間範圍內的照護紀錄
        /// </summary>
        /// <param name="startTime">指定起始日期的 unix timestamp ms</param>
        /// <param name="endTime">指定結束日期的 unix timestamp ms</param>
        ///  <param name="cardId">身份證號或病歷號</param>
        /// <returns>回傳<see cref="CareRecordByIdContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ScopeAuthorize(Scopes.READ_CARE_RECORD_BY_ID)]
        [HttpGet("period/{cardId}")]
        public async Task<ActionResult<ResponseContract<CareRecordByIdContract>>> GetByPeriodDateAsync(
            [FromQuery(Name = "startTime")] long startTime,
            [FromQuery(Name = "endTime")] long endTime,
            [FromRoute(Name = "cardId")] string cardId)
        {
            try
            {
                var datas = (await _repositoryWrapper.PatientCareRecordRepoService.GetByCondtionAsync(
                            x => x.RecordTimestamp >= startTime && x.RecordTimestamp < endTime))
                            .Where(x => x.CardId.ToLower().ToMD5() == cardId);
                var values = _mapper.Map<List<CareRecordByIdContract>>(datas);
                return Ok(new ResponseContract<List<CareRecordByIdContract>>(values.OrderBy(x => x.RecordTimestamp).ToList()));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return Ok(new ResponseContract<List<CareRecordByIdContract>>(new List<CareRecordByIdContract>()));
            }
        }
    }
}