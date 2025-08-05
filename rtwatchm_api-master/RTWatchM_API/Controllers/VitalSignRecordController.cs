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
    /// 有關 VitalSignRecord 的 API
    /// </summary>
    [Route("api/v1/vital_sign_record")]
    [Produces("application/json")]
    [Authorize]
    public class VitalSignRecordController : Controller
    {
        private const long ONE_DAY_MILLISECONDS = 24 * 60 * 60 * 1000;

        private const string CATEGORY_BLOOD_PRESSURE = "bloodPressure";
        private const string CATEGORY_BLOOD_SUGAR = "bloodSugar";
        private const string CATEGORY_BLOOD = "blood";

        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="VitalSignRecordController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>
        /// <param name="mapper">Auto mapper</param>
        public VitalSignRecordController(IRepositoryWrapper repositoryWrapper, IMapper mapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = mapper;
        }

        /// <summary>
        /// 取得指定日期之後的量測資料
        /// </summary>
        /// <param name="timestamp">指定日期的 unix timestamp ms</param>
        /// <returns>回傳<see cref="VitalSignRecordContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.ReadVitalSignRecords)]
        [HttpGet("{timestamp}")]
        public async Task<ActionResult<ResponseContract<VitalSignRecordContract>>> GetByDateAsync(long timestamp)
        {
            try
            {
                var data = await _repositoryWrapper.VitalSignRecordRepoService.GetByCondtionAsync(x => x.MeasureTimestamp >= timestamp);
                var values = _mapper.Map<List<VitalSignRecordContract>>(data);
                return Ok(new ResponseContract<List<VitalSignRecordContract>>(values.OrderBy(x => x.MeasureTimestamp).ToList()));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return Ok(new ResponseContract<List<VitalSignRecordContract>>(new List<VitalSignRecordContract>()));
            }
        }

        /// <summary>
        /// 取得時間範圍內的量測資料
        /// </summary>
        /// <param name="startTime">指定起始日期的 unix timestamp ms</param>
        /// <param name="endTime">指定結束日期的 unix timestamp ms</param>
        ///  <param name="cardId">身份證號或病歷號</param>
        /// <returns>回傳<see cref="VitalSignRecordByIdContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.ReadVitalSignRecords)]
        [HttpGet("period/{cardId}")]
        public async Task<ActionResult<ResponseContract<VitalSignRecordByIdContract>>> GetByPeriodDateAsync(
            [FromQuery(Name = "startTime")] long startTime,
            [FromQuery(Name = "endTime")] long endTime,
            [FromRoute(Name = "cardId")] string cardId)
        {
            try
            {
                endTime = endTime.ToDateTime().AddDays(1).ToUnixTimestamp();
                var query = (await _repositoryWrapper.VitalSignRecordRepoService.GetByCondtionAsync(
                x => x.MeasureTimestamp >= startTime &&
                          x.MeasureTimestamp < endTime)).Where(x => x.CardId == cardId);
                var values = _mapper.Map<List<VitalSignRecordByIdContract>>(query);
                var memberRecord = (await _repositoryWrapper.MemberRecordRepoService.GetAllAsync()).Where(x => x.CardId == cardId).FirstOrDefault();
                if (memberRecord != null)
                {
                    foreach (var item in values)
                    {
                        item.IdNumber = memberRecord.IdNumber;
                        item.Name = memberRecord.Name;
                        item.BirthdayTimestamp = memberRecord.BirthdayTimestamp;
                    }
                }

                return Ok(new ResponseContract<List<VitalSignRecordByIdContract>>(values.OrderBy(x => x.MeasureTimestamp).ToList()));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return Ok(new ResponseContract<List<VitalSignRecordByIdContract>>(new List<VitalSignRecordByIdContract>()));
            }
        }

        /// <summary>
        /// 取得時間範圍內的量測資料
        /// </summary>
        /// <param name="startTime">指定起始日期的 unix timestamp ms</param>
        /// <param name="endTime">指定結束日期的 unix timestamp ms</param>
        ///  <param name="cardId">身份證號或病歷號</param>
        /// <returns>回傳<see cref="VitalSignDailyRecordContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.READ_VITAL_SIGN_DAILY_RECORDS)]
        [HttpGet("daily/{cardId}")]
        public async Task<ActionResult<ResponseContract<VitalSignDailyRecordContract>>> GetByPeriodChartDateAsync(
            [FromQuery(Name = "startTime")] long startTime,
            [FromQuery(Name = "endTime")] long endTime,
            [FromRoute(Name = "cardId")] string cardId)
        {
            try
            {
                endTime = endTime.ToDateTime().AddDays(1).ToUnixTimestamp();
                var query = await _repositoryWrapper.VitalSignRecordRepoService.GetByCondtionAsync(
                x => x.MeasureTimestamp >= startTime
                    && x.MeasureTimestamp < endTime);
                var items = _mapper.Map<List<VitalSignRecordContract>>(query.Where(x => x.CardId == cardId));
                List<VitalSignDailyRecordContract> result = new List<VitalSignDailyRecordContract>();
                var keys = GetDailyVitalSignKeys(items);
                for (long i = startTime; i < endTime; i += ONE_DAY_MILLISECONDS)
                {
                    var value = new VitalSignDailyRecordContract
                    {
                        MeasureTimestamp = i,
                        Remark = GetDailyRemark(i, items),
                        Values = GetDailyVitalSigns(i, keys, items)
                    };
                    result.Add(value);
                }

                return Ok(new ResponseContract<List<VitalSignDailyRecordContract>>(result));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return Ok(new ResponseContract<List<VitalSignDailyRecordContract>>(new List<VitalSignDailyRecordContract>()));
            }
        }
        private List<string> GetDailyVitalSignKeys(List<VitalSignRecordContract> values)
        {
            List<string> keys = values
                .SelectMany(x => x.VitalSignDict)
                .Select(x => x["Key"])
                .Distinct()
                .ToList();
            return keys;
        }

        private Dictionary<string, object?> GetDailyVitalSigns(long startTime, List<string> keys, List<VitalSignRecordContract> values)
        {
            var data = values.Where((x => x.MeasureTimestamp >= startTime && x.MeasureTimestamp < startTime + ONE_DAY_MILLISECONDS)).OrderBy(x => x.MeasureTimestamp);
            var result = new Dictionary<string, object?>();
            foreach (var key in keys)
            {
                var value = data.SelectMany(x => x.VitalSignDict).Where(x => x["Key"] == key).Select(x => x["Value"]).LastOrDefault();
                result.Add(key, value != null ? value.ToDouble() : null);
            }
            return result;
        }

        private string GetDailyRemark(long i, List<VitalSignRecordContract> items)
        {
            var item = items.OrderBy(x => x.MeasureTimestamp).LastOrDefault(x => x.MeasureTimestamp >= i && x.MeasureTimestamp < i + ONE_DAY_MILLISECONDS);
            return item?.Remark ?? string.Empty;
        }

        /// <summary>
        /// 新增生理資料
        /// </summary>
        /// <param name="value">提供要寫入的<see cref="VitalSignRecordCreationContract"/>資料</param>
        /// <returns>傳回寫入的<see cref="ActionResult"/></returns>
        /// <response code="400">新增量測資料失敗</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ScopeAuthorize(Scopes.CreateVitalSignRecords)]
        [HttpPost]
        public async Task<ActionResult<ResponseContract<bool>>> CreateAsync([FromBody] VitalSignRecordCreationContract value)
        {
            if (ModelState.IsValidError(out List<string> errors))
            {
                var msg = string.Join(",", errors);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
            }
            try
            {
                var data = _repositoryWrapper.Mapper.Map<VitalSignRecordCreationContract, VitalSignRecord>(value);
                _repositoryWrapper.VitalSignRecordRepoService.Create(data);
                var result = await _repositoryWrapper.VitalSignRecordRepoService.SaveAsync();
                return Ok(new ResponseContract<bool>(result));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex, $"新增量測資料失敗 data:{value.ToJsonSerialize()}");
                return this.ErrorResponse(StatusCodes.Status400BadRequest, "新增量測資料失敗");
            }
        }

        /// <summary>
        /// 更新上傳紀錄
        /// </summary>
        /// <param name="measureId">生理資訊id</param>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ScopeAuthorize(Scopes.UpdateVitalSignRecords)]
        [HttpPut("uploadStatus/{measureId}")]
        public async Task<ActionResult<ResponseContract<bool>>> Modify([FromRoute(Name = "measureId")] string measureId)
        {
            try
            {
                var value = new VitalSignRecordUpdateContract();
                var src = await _repositoryWrapper.VitalSignRecordRepoService.GetByIdAsync(measureId);
                if (src == null)
                {
                    var msg = $"指定參數:{measureId} 不存在";
                    _logger.Warn(new ArgumentNullException(msg));
                    return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
                }

                var data = _mapper.Map(value, src);
                _repositoryWrapper.VitalSignRecordRepoService.Update(data);
                var result = await _repositoryWrapper.SettingRepoService.SaveAsync();
                return Ok(new ResponseContract<bool>(result));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex, $"更新失敗 measureId:{measureId} 不存在");
                return this.ErrorResponse(StatusCodes.Status400BadRequest, $"更新失敗 measureId:{measureId} 不存在");
            }
        }

        /// <summary>
        /// 取得需上傳的生理資訊列表
        /// </summary>
        /// <returns>回傳<see cref="VitalSignRecordContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.ReadVitalSignRecords)]
        [HttpGet("upload")]
        public async Task<ActionResult<ResponseContract<List<VitalSignRecordContract>>>> GetPendingUpdateAsync()
        {
            try
            {
                var data = await _repositoryWrapper.VitalSignRecordRepoService.GetByCondtionAsync(x => x.UploadState != (int)UploadStatus.Success);
                var values = _mapper.Map<List<VitalSignRecordContract>>(data).OrderBy(x => x.MeasureTimestamp).ToList();
                return Ok(new ResponseContract<List<VitalSignRecordContract>>(values));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return Ok(new ResponseContract<List<VitalSignRecordContract>>(new List<VitalSignRecordContract>()));
            }
        }

        /// <summary>
        /// 取得使用者特定時間區間特定類別的量測資料[血壓，血糖，血液]
        /// </summary>
        /// <returns>回傳<see cref="VitalSignCategoryDataContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ScopeAuthorize(Scopes.READ_CATEGORY_VITAL_SIGN_RECORDS)]
        [HttpGet("period/category/{cardId}")]
        public async Task<ActionResult<ResponseContract<VitalSignCategoryDataContract>>> GetByPeriodCategoryDataAsync(
            [FromQuery(Name = "startTime")] long startTime,
            [FromQuery(Name = "endTime")] long endTime,
            [FromRoute(Name = "cardId")] string cardId)
        {
            try
            {
                var datas = (await _repositoryWrapper.VitalSignRecordRepoService.GetByCondtionAsync(
                    x => x.MeasureTimestamp >= startTime && x.MeasureTimestamp < endTime))
                    .Where(x => x.CardId.ToLower().ToMD5() == cardId)
                    .ToList();
                var categoryResults = HandleVitalSignCategories(datas);
                return Ok(new ResponseContract<List<VitalSignCategoryDataContract>>(
                    categoryResults.OrderBy(x => x.MeasureTimestamp).ToList()));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return Ok(new ResponseContract<List<VitalSignCategoryDataContract>>(
                    new List<VitalSignCategoryDataContract>()));
            }
        }

        private List<VitalSignCategoryDataContract> HandleVitalSignCategories(List<VitalSignRecord> records)
        {
            var categoryResults = new List<VitalSignCategoryDataContract>();
            var categoryRules = GetCategoryRules();

            foreach (var record in records)
            {
                var recordCategories = CreateCategoriesForRecord(record, categoryRules);
                categoryResults.AddRange(recordCategories);
            }
            return categoryResults;
        }

        private Dictionary<string, HashSet<string>> GetCategoryRules()
        {
            return new Dictionary<string, HashSet<string>>
            {
                {
                    CATEGORY_BLOOD_PRESSURE,
                    new HashSet<string>
                    {
                        MeasureCode.SystolicBloodPressure.GetDescription(),
                        MeasureCode.DiastolicBloodPressure.GetDescription(),
                        MeasureCode.Pulse.GetDescription()
                    }
                },
                {
                    CATEGORY_BLOOD_SUGAR,
                    new HashSet<string> {
                        MeasureCode.BeforeSugar.GetDescription(),
                        MeasureCode.AfterSugar.GetDescription()
                    }
                },
                {
                    CATEGORY_BLOOD,
                    new HashSet<string> {
                        MeasureCode.BeforeSugar.GetDescription(),
                        MeasureCode.AfterSugar.GetDescription(),
                        MeasureCode.HbA1c.GetDescription(),
                        MeasureCode.Cholesterol.GetDescription(),
                        MeasureCode.HDL.GetDescription(),
                        MeasureCode.LDL.GetDescription(),
                        MeasureCode.Triglyceride.GetDescription(),
                        MeasureCode.GPT.GetDescription(),
                        MeasureCode.ACRatio.GetDescription(),
                        MeasureCode.BUN.GetDescription(),
                        MeasureCode.Creatinine.GetDescription(),
                        MeasureCode.UricAcid.GetDescription()
                    }
                }
            };
        }

        private List<VitalSignCategoryDataContract> CreateCategoriesForRecord(
            VitalSignRecord record,
            Dictionary<string, HashSet<string>> categoryRules)
        {
            var categories = new List<VitalSignCategoryDataContract>();
            var recordDict = record.VitalSignDict.ToDictionary(x => x["Key"], x => x["Value"]);
            var existingKeys = recordDict.Keys.ToHashSet();
            foreach (var rule in categoryRules)
            {
                var intersectKeys = existingKeys.Intersect(rule.Value);
                if (intersectKeys.Any())
                {
                    // 如果key是血液檢查，但沒有包含P開頭的key，則不加入
                    // P開頭的key是從個管同步來的血液檢查
                    if (rule.Key == CATEGORY_BLOOD && !intersectKeys.Any(x => x.StartsWith("P")))
                    {
                        continue;
                    }
                    var data = CreateCategoryData(rule.Key, rule.Value, recordDict);
                    data.MeasureTimestamp = record.MeasureTimestamp;
                    categories.Add(data);
                }
            }
            return categories;
        }

        private VitalSignCategoryDataContract CreateCategoryData(
            string categoryType,
            HashSet<string> categoryKeys,
            Dictionary<string, string> recordDict)
        {
            var categoryDict = new Dictionary<string, string?>();
            categoryDict = categoryKeys.ToDictionary(
                key => key,
                key => recordDict.TryGetValue(key, out var value) ? value : default
            );
            return new VitalSignCategoryDataContract
            {
                Type = categoryType,
                VitalSignDict = categoryDict
            };
        }
    }
}