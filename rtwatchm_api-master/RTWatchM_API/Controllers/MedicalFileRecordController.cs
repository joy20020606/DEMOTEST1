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
    /// 有關 MedicalFileRecord 的 API
    /// </summary>
    [Route("api/v1/medical-file-record")]
    [Produces("application/json")]
    [Authorize]
    public class MedicalFileRecordController : Controller
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="MedicalFileRecordController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>
        /// <param name="mapper">Auto mapper</param>
        public MedicalFileRecordController(IRepositoryWrapper repositoryWrapper, IMapper mapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = mapper;
        }

        /// <summary>
        /// 取得使用者在時間範圍內的醫療相關影像資料
        /// </summary>
        /// <param name="startTime">指定起始日期的 unix timestamp ms</param>
        /// <param name="endTime">指定結束日期的 unix timestamp ms</param>
        ///  <param name="cardId">身份證號或病歷號</param>
        /// <returns>回傳<see cref="MedicalFileRecordByIdContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.READ_MEDICAL_FILE_BY_ID)]
        [HttpGet("period/{cardId}")]
        public async Task<ActionResult<ResponseContract<MedicalFileRecordByIdContract>>> GetByPeriodDateAsync(
            [FromQuery(Name = "startTime")] long startTime,
            [FromQuery(Name = "endTime")] long endTime,
            [FromRoute(Name = "cardId")] string cardId)
        {
            try
            {
                var datas = (await _repositoryWrapper.MedicalFileRecordRepoService.GetByCondtionAsync(
                            x => x.RecordTimestamp >= startTime && x.RecordTimestamp < endTime && x.CardIdHash == cardId && x.ExtensionName != ".dcm"));

                var values = _mapper.Map<List<MedicalFileRecordByIdContract>>(datas);
                return Ok(new ResponseContract<List<MedicalFileRecordByIdContract>>(values.OrderBy(x => x.MeasureTimestamp).ToList()));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return Ok(new ResponseContract<List<MedicalFileRecordByIdContract>>(new List<MedicalFileRecordByIdContract>()));
            }
        }

    }
}