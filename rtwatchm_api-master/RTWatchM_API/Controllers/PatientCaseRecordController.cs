using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using RTWatchM_API.Services;
using RTWatchM_API.Utils;

namespace RTWatchM_API.Controllers
{
    /// <summary>
    /// 有關 PatientCaseRecord 的 API
    /// </summary>
    [Authorize]
    [Route("api/v1/patient_case")]
    [Produces("application/json")]
    public class PatientCaseRecordController : Controller
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="PatientCaseRecordController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>

        public PatientCaseRecordController(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = repositoryWrapper.Mapper;
        }


        /// <summary>
        /// 新增病患收案資訊
        /// </summary>
        /// <param name="value">提供要寫入的<see cref="PatientCaseRecordCreationContract"/>資料</param>
        /// <response code="400">建立病患收案失敗</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ScopeAuthorize(Scopes.CreatePatientCaseRecords)]
        [HttpPost]
        public async Task<ActionResult<ResponseContract<PatientCaseRecordContract>>> CreateAsync([FromBody] PatientCaseRecordCreationContract value)
        {
            if (ModelState.IsValidError(out List<string> errors))
            {
                var msg = string.Join(",", errors);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
            }
            try
            {
                var data = _repositoryWrapper.Mapper.Map<PatientCaseRecordCreationContract, PatientCaseRecord>(value);
                var result = await _repositoryWrapper.PatientCaseRecordRepoService.IsExistAsync(value.Id);
                if ( result )
                    _repositoryWrapper.PatientCaseRecordRepoService.Update(data);
                else
                    _repositoryWrapper.PatientCaseRecordRepoService.Create(data);

                await _repositoryWrapper.PatientCaseRecordRepoService.SaveAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "發生例外問題");
            }
        }


        /// <summary>
        /// 修改病患收案資訊
        /// </summary>
        /// <param name="value">要修改的<see cref="PatientCaseRecordUpdateContract"/></param>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ScopeAuthorize(Scopes.UpdatePatientCaseRecords)]
        [HttpPut]
        public async Task<ActionResult<PatientCaseRecord>> Modify([FromBody] PatientCaseRecordUpdateContract value)
        {
            if (ModelState.IsValidError(out List<string> errors))
            {
                var msg = string.Join(",", errors);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
            }

            try
            {
                var result = await _repositoryWrapper.PatientCaseRecordRepoService.GetByIdAsync(value.Id);
                if (result == null)
                {
                    var msg = $"無開案資訊, 無法結案";
                    _logger.Warn(new ArgumentNullException(msg));
                    return this.ErrorResponse(StatusCodes.Status404NotFound, msg);
                }

                var data = _mapper.Map(value, result);
                _repositoryWrapper.PatientCaseRecordRepoService.Update(data);
                await _repositoryWrapper.PatientCaseRecordRepoService.SaveAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message, $"更新失敗 value:{value.ToJsonSerialize(Newtonsoft.Json.Formatting.Indented)}");
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "發生例外問題");
            }
        }




    }
}
