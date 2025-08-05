using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RTWatchM_API.Models;
using RTWatchM_API.Services;
using RTWatchM_API.Contracts;
using DB = RTWatchM_API.Models.DbRepository;
using System.Linq.Expressions;

namespace RTWatchM_API.Controllers
{
    [ApiController]
    [Route("api/v1/device_monitoring")]
    [Produces("application/json")]
    public class DeviceMonitoringController : Controller
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;
        private readonly IRedisService _redisService;

        private const long ONE_DAY_MILLISECONDS = 24 * 60 * 60 * 1000;

        /// <summary>
        /// 初始化 <see cref="DeviceMonitoringController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>
        /// <param name="mapper">Auto mapper</param>
        /// <param name="redisService">資料倉儲(DB Repository)</param>

        public DeviceMonitoringController(IRedisService redisService, IRepositoryWrapper repositoryWrapper, IMapper mapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = mapper;
            _redisService = redisService;
        }

        /// <summary>
        /// 獲取所有設備的監控狀態
        /// </summary>
        /// <returns>設備監控狀態列表</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ScopeAuthorize(Scopes.GET_DEVICE_STATUS)]
        [HttpGet("status")]
        public async Task<ActionResult<List<DeviceStatusContract>>> GetDeviceStatus()
        {
            try
            {
                var devices = await _repositoryWrapper.DevicesRepoService.GetByCondtionAsync(x => x.Enabled == true);
                var deviceStatuses = await _redisService.CheckKeysExistenceBatchAsync(devices.Select(x => x.DeviceId).ToList());
                var deviceLastMeasurements = await GetDeviceMeasurements(devices.Select(x => x.DeviceId).ToList());
                var values = _mapper.Map<List<DeviceStatusContract>>(devices);
                foreach (var item in values)
                {
                    if (deviceStatuses.ContainsKey(item.DeviceId))
                    {
                        item.IsAlive = deviceStatuses[item.DeviceId];
                    }
                    if (deviceLastMeasurements.ContainsKey(item.DeviceId))
                    {
                        item.MeasurementTime = deviceLastMeasurements[item.DeviceId];
                    }
                }
                return Ok(new ResponseContract<List<DeviceStatusContract>>(values));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, ex.Message);
            }
        }

        private async Task<Dictionary<string, long>> GetDeviceMeasurements(List<string> ids)
        {
            var measurements = (await _repositoryWrapper.DeviceMeasurementRepoService
                .GetByCondtionAsync(x => ids.Contains(x.DeviceId)))
                .GroupBy(x => x.DeviceId)
                .ToDictionary(x => x.Key, x => x.Max(y => y.MeasureTime));
            if (measurements.Count == ids.Count)
            {
                return measurements;
            }
            var missingIds = ids.Except(measurements.Keys).ToList();
            var measurementsInMeasurementSummary = (await _repositoryWrapper.MeasurementSummaryRepoService
                .GetByCondtionAsync(x => missingIds.Contains(x.DeviceId)))
                .GroupBy(x => x.DeviceId)
                .ToDictionary(x => x.Key, x => x.Max(y => y.MeasureTime));
            foreach (var item in measurementsInMeasurementSummary)
            {
                measurements.Add(item.Key, item.Value);
            }
            return measurements;
        }

        /// <summary>
        /// 獲取指定時間範圍和設備的測量資料統計
        /// </summary>
        /// <param name="start">開始時間戳 (毫秒)</param>
        /// <param name="end">結束時間戳 (毫秒)</param>
        /// <param name="ids">設備MAC地址列表，以逗號分隔</param>
        /// <returns>設備測量資料統計列表</returns>
        [HttpGet("measurements")]
        [ScopeAuthorize(Scopes.GET_MEASUREMENT_COUNT_RECORD)]
        public async Task<ActionResult<List<DeviceCountRecordContract>>> GetDeviceMeasurementCountRecord(
            [FromQuery] long start,
            [FromQuery] long end,
            [FromQuery] string ids = "")
        {
            try
            {
                var endTime = end == 0 ? end : end + ONE_DAY_MILLISECONDS;
                var idsList = string.IsNullOrEmpty(ids) ? new List<string>() : ids.Split(',').ToList();
                List<DeviceCountRecordContract> values = await GetDeviceMeasurementRecords(idsList, start, endTime);
                values = values.OrderByDescending(x => x.MeasureDate).ToList();
                return Ok(new ResponseContract<List<DeviceCountRecordContract>>(values));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex);
                return this.ErrorResponse(StatusCodes.Status400BadRequest, ex.Message);
            }
        }

        private async Task<List<DeviceCountRecordContract>> GetDeviceMeasurementRecords(List<string> idsList, long start, long end)
        {
            List<DeviceMeasurementView> values;
            if (idsList.Count == 0 && (start == 0 || end == 0))
            {
                values = await _repositoryWrapper.DeviceMeasurementViewRepoService.GetAllAsync();
                return _mapper.Map<List<DeviceCountRecordContract>>(values).Take(Program.MAX_API_RETURN_LIMIT).ToList();
            }
            Expression<Func<DB.DeviceMeasurementView, bool>> expression = GetExpression(idsList, start, end);
            values = await _repositoryWrapper.DeviceMeasurementViewRepoService.GetByCondtionAsync(expression);
            return _mapper.Map<List<DeviceCountRecordContract>>(values);
        }

        private Expression<Func<DB.DeviceMeasurementView, bool>> GetExpression(List<string> idsList, long start, long end)
        {
            var hasTime = start > 0 && end > 0;
            var haveIds = idsList.Count > 0;
            if (hasTime && haveIds)
            {
                return x => idsList.Contains(x.DeviceId) && x.MeasureDate >= start && x.MeasureDate < end;
            }
            if (hasTime)
            {
                return x => x.MeasureDate >= start && x.MeasureDate < end;
            }
            return x => idsList.Contains(x.DeviceId);
        }
    }
}