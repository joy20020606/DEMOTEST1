using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.AspNetCore.Mvc;
using RTWatchM_API.Contracts;
using RTWatchM_API.Services;
using RTWatchM_API.Enums;
using Microsoft.AspNetCore.Authorization;
using RTWatchM_API.Models;
using RTWatchM_API.Utils;
using System.Text.RegularExpressions;

namespace RTWatchM_API.Controllers
{
	/// <summary>
	/// 有關 Device 的 API
	/// </summary>
	[Route("api/v1/devices")]
	[Produces("application/json")]
	[Authorize]
	public class DeviceController : Controller
	{
		private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
		private IRepositoryWrapper _repositoryWrapper;
		private IMapper _mapper;

		/// <summary>
		/// 初始化 <see cref="DeviceController"/>
		/// </summary>
		/// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>
		/// <param name="mapper">Auto mapper</param>
		public DeviceController(IRepositoryWrapper repositoryWrapper, IMapper mapper)
		{
			_repositoryWrapper = repositoryWrapper;
			_mapper = mapper;
		}

		/// <summary>
		/// 取得所有設備資料
		/// </summary>
		/// <returns>回傳設備資料陣列</returns>
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ScopeAuthorize(Scopes.READ_DEVICES)]
		[HttpGet]
		public async Task<ActionResult<List<DeviceContract>>> GetAllAsync()
		{
			try
			{
				var data = await _repositoryWrapper.DevicesRepoService.GetAllAsync();
				var values = _mapper.Map<List<DeviceContract>>(data).Take(Program.MAX_API_RETURN_LIMIT).ToList();
				return Ok(new ResponseContract<List<DeviceContract>>(values));
			}
			catch (Exception ex)
			{
				_logger.Warn(ex);
				return Ok(new ResponseContract<List<DeviceContract>>(new List<DeviceContract>()));
			}
		}

		/// <summary>
		/// 新增設備
		/// </summary>
		/// <param name="value">提供要寫入的設備資料</param>
		/// <returns>傳回寫入結果</returns>
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ScopeAuthorize(Scopes.CREATE_DEVICE)]
		[HttpPost]
		public async Task<ActionResult<ResponseContract<bool>>> CreateAsync([FromBody] DeviceCreationContract value)
		{
			if (ModelState.IsValidError(out List<string> errors))
			{
				var msg = string.Join(",", errors);
				return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
			}

			try
			{
				await ValidateDeviceExistence(value.DeviceId, false);
				var device = _mapper.Map<Device>(value);
				_repositoryWrapper.DevicesRepoService.Create(device);
				var result = await _repositoryWrapper.DevicesRepoService.SaveAsync();

				if (result)
				{
					return Ok(new ResponseContract<bool>(result));
				}

				return this.ErrorResponse(StatusCodes.Status400BadRequest, "新增設備失敗");
			}
			catch (ArgumentException ex)
			{
				_logger.Warn(ex.Message);
				return this.ErrorResponse(StatusCodes.Status400BadRequest, ex.Message);
			}
			catch (Exception ex)
			{
				_logger.Warn(ex, $"新增設備失敗 data:{value.ToJsonSerialize()}");
				return this.ErrorResponse(StatusCodes.Status400BadRequest, "新增設備失敗");
			}
		}

		/// <summary>
		/// 驗證設備是否存在，並根據期望的存在狀態進行檢查
		/// </summary>
		/// <param name="deviceId"></param>
		/// <param name="shouldExist">期望設備是否存在：true 表示應該存在，false 表示不應該存在。</param>
		private async Task ValidateDeviceExistence(string deviceId, bool shouldExist)
		{
			var exists = await CheckDeviceIsExist(deviceId);
			if (shouldExist == exists) return;
			var message = shouldExist ? "不存在" : "已存在";
			throw new ArgumentException($"{deviceId}{message}");
		}

		private async Task<bool> CheckDeviceIsExist(string deviceId)
		{
			var existingDevice = await _repositoryWrapper.DevicesRepoService.GetByIdAsync(deviceId);
			return existingDevice != null;
		}

		/// <summary>
		/// 更新設備資料
		/// </summary>
		/// <param name="mac">設備MAC地址</param>
		/// <param name="value">更新的設備資料</param>
		/// <returns>傳回更新結果</returns>
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ScopeAuthorize(Scopes.UPDATE_DEVICE)]
		[HttpPut("{mac}")]
		public async Task<ActionResult<ResponseContract<bool>>> UpdateAsync(string mac, [FromBody] DeviceUpdateContract value)
		{
			if (ModelState.IsValidError(out List<string> errors))
			{
				var msg = string.Join(",", errors);
				return this.ErrorResponse(StatusCodes.Status400BadRequest, msg);
			}

			try
			{
				await ValidateDeviceExistence(mac, true);
				var device = _mapper.Map<Device>(value);
				device.DeviceId = mac;
				_repositoryWrapper.DevicesRepoService.Update(device);
				var result = await _repositoryWrapper.DevicesRepoService.SaveAsync();

				if (result)
				{
					return Ok(new ResponseContract<bool>(result));
				}

				return this.ErrorResponse(StatusCodes.Status400BadRequest, "更新設備失敗");
			}
			catch (ArgumentException ex)
			{
				_logger.Warn(ex.Message);
				return this.ErrorResponse(StatusCodes.Status400BadRequest, ex.Message);
			}
			catch (Exception ex)
			{
				_logger.Warn(ex.Message, $"更新設備失敗 mac:{mac}, data:{value.ToJsonSerialize()}");
				return this.ErrorResponse(StatusCodes.Status400BadRequest, "更新設備失敗");
			}
		}

		/// <summary>
		/// 刪除指定設備
		/// </summary>
		/// <param name="mac">設備MAC地址</param>
		/// <returns>傳回刪除結果</returns>
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ScopeAuthorize(Scopes.DELETE_DEVICE)]
		[HttpDelete("{mac}")]
		public async Task<ActionResult> DeleteAsync(string mac)
		{
			try
			{
				var value = await _repositoryWrapper.DevicesRepoService.GetByIdAsync(mac);
				if (value == null)
				{
					return this.ErrorResponse(StatusCodes.Status404NotFound, $"{mac} 不存在");
				}

				_repositoryWrapper.DevicesRepoService.Delete(value);
				var result = await _repositoryWrapper.DevicesRepoService.SaveAsync();

				if (result)
				{
					return NoContent();
				}
			}
			catch (Exception ex)
			{
				_logger.Warn(ex);
			}

			return this.ErrorResponse(StatusCodes.Status400BadRequest, "刪除設備失敗");
		}

		/// <summary>
		/// 批次新增設備
		/// </summary>
		/// <param name="values">提供要批次寫入的設備資料</param>
		/// <returns>傳回批次寫入結果</returns>
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ScopeAuthorize(Scopes.BATCH_CREATE_DEVICES)]
		[HttpPost("batch")]
		public async Task<ActionResult<ResponseContract<bool>>> BatchUpsertAsync([FromBody] List<DeviceCreationContract> values)
		{
			if (ModelState.IsValidError(out List<string> errors))
			{
				List<string> error = GetErrorDeviceIds(values);
				return this.ErrorResponse(StatusCodes.Status400BadRequest, string.Join(",", error));
			}

			try
			{
				var result = await UpsertDevices(values);
				if (result)
				{
					return Ok(new ResponseContract<bool>(result));
				}
			}
			catch (Exception ex)
			{
				_logger.Warn(ex, $"批次新增設備失敗 data:{values.ToJsonSerialize()}");
			}
			return this.ErrorResponse(StatusCodes.Status400BadRequest, "批次新增設備失敗");
		}

		private async Task<bool> UpsertDevices(List<DeviceCreationContract> values)
		{
			foreach (var value in values)
			{
				bool existingDevice = await CheckDeviceIsExist(value.DeviceId);
				var device = _mapper.Map<Device>(value);
				if (existingDevice)
				{
					_repositoryWrapper.DevicesRepoService.Update(device);
				}
				else
				{
					_repositoryWrapper.DevicesRepoService.Create(device);
				}
			}
			return await _repositoryWrapper.DevicesRepoService.SaveAsync();
		}

		private List<string> GetErrorDeviceIds(List<DeviceCreationContract> values)
		{
			var error = new List<string>();

			foreach (var entry in ModelState.Where(ms => ms.Value.Errors.Count > 0))
			{
				string key = entry.Key;
				// key 的格式為 "[0].DevicdId"
				Match match = Regex.Match(key, @"\[(\d+)\]\.(\w+)");

				if (match.Success)
				{
					var index = int.Parse(match.Groups[1].Value);
					var field = match.Groups[2].Value;  // 錯誤的欄位名稱
					var deviceId = values[index].DeviceId;
					error.Add(deviceId);
				}
			}
			return error.Distinct().ToList();
		}
	}
}
