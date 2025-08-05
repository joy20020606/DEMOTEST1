using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using RTWatchM_API.Services;
using RTWatchM_API.Utils;
using System.Text.RegularExpressions;

namespace RTWatchM_API.Controllers
{
    /// <summary>
    /// 有關 MemberRecord 的 API
    /// </summary>
    [Authorize]
    [Route("api/v1/member_record")]
    [Produces("application/json")]
    public class MemberRecordController : Controller
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="MemberRecordController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>

        public MemberRecordController(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = repositoryWrapper.Mapper;
        }

        /// <summary>
        /// 取得所有的會員資訊
        /// </summary>
        /// <returns>回傳<see cref="MemberRecord"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.ReadMemberRecords)]
        [HttpGet]
        public async Task<ActionResult<List<MemberRecordContract>>> GetAsync()
        {
            try
            {
                var data = await _repositoryWrapper.MemberRecordRepoService.GetAllAsync();
                var values = _mapper.Map<List<MemberRecordContract>>(data).Take(Program.MAX_API_RETURN_LIMIT).ToList();
                return Ok(new ResponseContract<List<MemberRecordContract>>(values));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex);
                return Ok(new ResponseContract<List<MemberRecordContract>>(new List<MemberRecordContract>()));
            }
        }

        /// <summary>
        ///  取得指定的會員資訊
        /// </summary>
        /// <param name="cardId">指定的會員卡號</param>
        /// <param name="groupNo">指定的群組名稱</param>
        /// <returns>回傳<see cref="MemberRecord"/></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.ReadMemberRecords)]
        [HttpGet("{groupNo}/cardId/{cardId}")]
        public async Task<ActionResult<ResponseContract<MemberRecordContract>>> GetMemberRecordByCardIdAsync(
            [FromRoute(Name = "groupNo")] string groupNo,
            [FromRoute(Name = "cardId")] string cardId)
        {
            try
            {
                var id = CommonUtils.GetHashId(cardId, groupNo);
                var data = await _repositoryWrapper.MemberRecordRepoService.GetByIdAsync(id);
                var value = _mapper.Map<MemberRecordContract>(data);
                return Ok(new ResponseContract<MemberRecordContract>(value));

            }
            catch (Exception ex)
            {
                _logger.Warn(ex);
                return Ok(new ResponseContract<MemberRecordContract>(new MemberRecordContract()));
            }
        }

        /// <summary>
        ///  依病歷號或身份證號取得指定的會員資訊
        /// </summary>
        /// <param name="groupNo">指定的群組代碼</param>
        /// <param name="cardId">指定的卡號或病歷號</param>
        /// <param name="idNumber">指定的身份證號</param>
        /// <returns>回傳<see cref="MemberRecordContract"/></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.ReadMemberByIdRecords)]
        [HttpGet("{groupNo}/byId")]
        public async Task<ActionResult<ResponseContract<List<MemberRecordContract>>>> GetMemberRecordByIdAsync(
            [FromRoute(Name = "groupNo")] string groupNo,
            [FromQuery(Name = "cardId")] string cardId,
            [FromQuery(Name = "idNumber")] string idNumber)
        {
            if (string.IsNullOrEmpty(cardId) && string.IsNullOrEmpty(idNumber))
            {
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "病歷號或身份證號至少要有一項必須提供");
            }

            try
            {
                if (!string.IsNullOrEmpty(cardId))
                {
                    var id = CommonUtils.GetHashId(cardId, groupNo);
                    var data = await _repositoryWrapper.MemberRecordRepoService.GetByIdAsync(id);
                    var valueList = new List<MemberRecordContract> { _mapper.Map<MemberRecordContract>(data) };
                    return Ok(new ResponseContract<List<MemberRecordContract>>(valueList));
                }

                var query = await _repositoryWrapper.MemberRecordRepoService.GetByCondtionAsync(x => x.GroupNo == groupNo);
                var items = _mapper.Map<List<MemberRecordContract>>(query.Where(x => x.CardId == cardId || x.IdNumber == idNumber));
                if (items.Count == 0)
                {
                    return this.ErrorResponse(StatusCodes.Status400BadRequest, "查無此身份證號");
                }
                return Ok(new ResponseContract<List<MemberRecordContract>>(items));

            }
            catch (Exception ex)
            {
                _logger.Warn(ex);
                return Ok(new ResponseContract<MemberRecordContract>(new MemberRecordContract()));
            }
        }

        /// <summary>
        /// 新增會員內容
        /// </summary>
        /// <param name="value">提供要寫入的<see cref="MemberRecordCreationContract"/>資料</param>
        /// <returns>傳回寫入的<see cref="MemberRecordCreationContract"/></returns>
        /// <response code="400">建立會員失敗</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ScopeAuthorize(Scopes.CreateMemberRecords)]
        [HttpPost]
        public async Task<ActionResult<ResponseContract<MemberRecordContract>>> CreateAsync([FromBody] MemberRecordCreationContract value)
        {
            if (ModelState.IsValidError(out List<string> errors))
            {
                var msg = string.Join(",", errors);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
            }
            try
            {
                var data = _repositoryWrapper.Mapper.Map<MemberRecordCreationContract, MemberRecord>(value);
                _repositoryWrapper.MemberRecordRepoService.Create(data);
                if (await _repositoryWrapper.MemberRecordRepoService.SaveAsync())
                {
                    var result = await _repositoryWrapper.MemberRecordRepoService.GetByIdAsync(value.Id);
                    return Ok(new ResponseContract<MemberRecordContract>(_mapper.Map<MemberRecordContract>(result)));
                }
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "會員資料已存在");
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "發生例外問題");
            }
        }


        /// <summary>
        /// 修改會員資料
        /// </summary>
        /// <param name="cardId">指定的ID</param>
        /// <param name="groupNo">指定的群組名稱</param>
        /// <param name="value">要修改的<see cref="MemberRecord"/></param>
        /// <returns>傳回修改後的 <see cref="MemberRecord"/> 內容</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ScopeAuthorize(Scopes.UpdateMemberRecords)]
        [HttpPut("{groupNo}/cardId/{cardId}")]
        public async Task<ActionResult<MemberRecord>> Modify(
            [FromRoute(Name = "groupNo")] string groupNo,
            [FromRoute(Name = "cardId")] string cardId,
            [FromBody] MemberRecordUpdateContract value)
        {
            try
            {
                if (ModelState.IsValidError(out List<string> errors))
                {
                    var msg = string.Join(",", errors);
                    return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
                }

                var id = CommonUtils.GetHashId(cardId, groupNo);
                var src = await _repositoryWrapper.MemberRecordRepoService.GetByIdAsync(id);
                if (src == null)
                {
                    var msg = $"指定參數:{cardId} 不存在";
                    _logger.Warn(new ArgumentNullException(msg));
                    return this.ErrorResponse(StatusCodes.Status404NotFound, msg);
                }

                var data = _mapper.Map(value, src);
                _repositoryWrapper.MemberRecordRepoService.Update(data);
                await _repositoryWrapper.MemberRecordRepoService.SaveAsync();
                var result = await _repositoryWrapper.MemberRecordRepoService.GetByIdAsync(id);
                return Ok(new ResponseContract<MemberRecordContract>(_mapper.Map<MemberRecordContract>(result)));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message, $"更新失敗 value:{value.ToJsonSerialize(Newtonsoft.Json.Formatting.Indented)}");
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "發生例外問題");
            }
        }



        /// <summary>
        /// 刪除指定的會員資料
        /// </summary>
        /// <param name="cardId">指定的會員卡號</param>
        /// <param name="groupNo">指定的群組名稱</param>
        /// <returns>傳回執行結果</returns>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ScopeAuthorize(Scopes.DeleteMemberRecords)]
        [HttpDelete("{groupNo}/cardId/{cardId}")]
        public async Task<ActionResult> Delete(
            [FromRoute(Name = "groupNo")] string groupNo,
            [FromRoute(Name = "cardId")] string cardId)
        {
            try
            {
                var id = CommonUtils.GetHashId(cardId, groupNo);
                var value = await _repositoryWrapper.MemberRecordRepoService.GetByIdAsync(id);
                if (value != default)
                {
                    _repositoryWrapper.MemberRecordRepoService.Delete(value);
                    var result = await _repositoryWrapper.MemberRecordRepoService.SaveAsync();
                    return NoContent();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.Warn(ex);
                return NotFound();
            }
        }


        /// <summary>
        /// 新增會員內容(輔大專用)
        /// </summary>
        /// <param name="value">提供要寫入的<see cref="MemberRecordFjuCreationContract"/>資料</param>
        /// <returns>傳回寫入的<see cref="MemberRecordFjuCreationContract"/></returns>
        /// <response code="400">建立會員失敗</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ScopeAuthorize(Scopes.CreateMemberRecords)]
        [HttpPost("fju")]
        public async Task<ActionResult<ResponseContract<MemberRecordContract>>> CreateFjuAsync([FromBody] MemberRecordFjuCreationContract value)
        {
            if (ModelState.IsValidError(out List<string> errors))
            {
                var msg = string.Join(",", errors);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
            }
            try
            {
                var data = _repositoryWrapper.Mapper.Map<MemberRecordFjuCreationContract, MemberRecord>(value);
                _repositoryWrapper.MemberRecordRepoService.Create(data);
                await _repositoryWrapper.MemberRecordRepoService.SaveAsync();

                var caseData = _repositoryWrapper.Mapper.Map<MemberRecordFjuCreationContract, PatientCaseRecord>(value);
                _repositoryWrapper.PatientCaseRecordRepoService.Create(caseData);
                await _repositoryWrapper.PatientCaseRecordRepoService.SaveAsync();

                var result = await _repositoryWrapper.MemberRecordRepoService.GetByIdAsync(value.Id);
                return Ok(new ResponseContract<MemberRecordContract>(_mapper.Map<MemberRecordContract>(result)));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "發生例外問題");
            }
        }

        /// <summary>
        /// 修改會員資料(輔大專用)
        /// </summary>
        /// <param name="cardId">指定的會員卡號</param>
        /// <param name="groupNo">指定的群組名稱</param>
        /// <param name="value">要修改的<see cref="MemberRecordFjuUpdateContract"/></param>
        /// <returns>傳回修改後的 <see cref="MemberRecord"/> 內容</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ScopeAuthorize(Scopes.UpdateMemberRecords)]
        [HttpPut("{groupNo}/byId")]
        public async Task<ActionResult<MemberRecord>> ModifyFjuAsync(
            [FromRoute(Name = "groupNo")] string groupNo,
            [FromQuery(Name = "cardId")] string cardId,
            [FromBody] MemberRecordFjuUpdateContract value)
        {
            try
            {
                if (ModelState.IsValidError(out List<string> errors))
                {
                    var msg = string.Join(",", errors);
                    return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
                }

                var id = CommonUtils.GetHashId(cardId, groupNo);
                var src = await _repositoryWrapper.MemberRecordRepoService.GetByIdAsync(id);
                if (src == null)
                {
                    var msg = $"指定參數:{cardId} 不存在";
                    _logger.Warn(new ArgumentNullException(msg));
                    return this.ErrorResponse(StatusCodes.Status404NotFound, msg);
                }

                var data = _mapper.Map(value, src);
                _repositoryWrapper.MemberRecordRepoService.Update(data);
                await _repositoryWrapper.MemberRecordRepoService.SaveAsync();

                var caseResult = await _repositoryWrapper.PatientCaseRecordRepoService.GetByIdAsync(id);
                if (caseResult == null)
                {
                    var caseData = _repositoryWrapper.Mapper.Map<MemberRecordFjuUpdateContract, PatientCaseRecord>(value);
                    caseData.Id = id;
                    _repositoryWrapper.PatientCaseRecordRepoService.Create(caseData);
                }
                else
                {
                    var caseData = _mapper.Map(value, caseResult);
                    _repositoryWrapper.PatientCaseRecordRepoService.Update(caseData);
                }
                await _repositoryWrapper.PatientCaseRecordRepoService.SaveAsync();

                var result = await _repositoryWrapper.MemberRecordRepoService.GetByIdAsync(id);
                return Ok(new ResponseContract<MemberRecordContract>(_mapper.Map<MemberRecordContract>(result)));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message, $"更新失敗 value:{value.ToJsonSerialize(Newtonsoft.Json.Formatting.Indented)}");
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "發生例外問題");
            }
        }






    }
}