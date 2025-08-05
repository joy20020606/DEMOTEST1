using Newtonsoft.Json;
using StackExchange.Redis;

namespace RTWatchM_API.Services
{
	/// <summary>
	/// Redis 服務實現
	/// </summary>
	public class RedisService : IRedisService
	{
		private readonly IConnectionMultiplexer _redis;
		private readonly IDatabase _database;

		/// <summary>
		/// 建構函式
		/// </summary>
		private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
		public RedisService(IConnectionMultiplexer redis)
		{
			_redis = redis;
			_database = redis.GetDatabase();
			_logger.Info($"已連接到 Redis");
		}

		/// <inheritdoc/>
		public async Task<bool> SetStringAsync(string key, string value, TimeSpan? expiry = null)
		{
			return await _database.StringSetAsync(key, value, expiry);
		}

		/// <inheritdoc/>
		public async Task<string> GetStringAsync(string key)
		{
			var value = await _database.StringGetAsync(key);
			return value.HasValue ? value.ToString() : null;
		}

		/// <inheritdoc/>
		public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry = null) where T : class
		{
			var json = JsonConvert.SerializeObject(value);
			return await SetStringAsync(key, json, expiry);
		}

		/// <inheritdoc/>
		public async Task<T> GetAsync<T>(string key) where T : class
		{
			var value = await GetStringAsync(key);
			if (string.IsNullOrEmpty(value))
				return null;

			return JsonConvert.DeserializeObject<T>(value);
		}

		/// <inheritdoc/>
		public async Task<bool> RemoveAsync(string key)
		{
			return await _database.KeyDeleteAsync(key);
		}

		/// <inheritdoc/>
		public async Task<bool> ExistsAsync(string key)
		{
			return await _database.KeyExistsAsync(key);
		}

		/// <inheritdoc/>
		public async Task<Dictionary<string, bool>> CheckKeysExistenceBatchAsync(List<string> keys)
		{
			var result = new Dictionary<string, bool>();

			if (keys == null || keys.Count == 0)
				return result;

			// 使用 Redis 批量操作
			var batch = _database.CreateBatch();
			var tasks = keys.Select(key =>
				new { Key = key, Task = batch.KeyExistsAsync(key) }).ToArray();

			batch.Execute();

			// 等待所有任務完成並整理結果
			foreach (var item in tasks)
			{
				result[item.Key] = await item.Task;
			}

			return result;
		}
	}
}
