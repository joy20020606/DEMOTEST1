namespace RTWatchM_API.Services
{
	/// <summary>
	/// Redis 服務介面
	/// </summary>
	public interface IRedisService
	{
		/// <summary>
		/// 設置字串值
		/// </summary>
		/// <param name="key">鍵</param>
		/// <param name="value">值</param>
		/// <param name="expiry">過期時間</param>
		/// <returns>是否成功</returns>
		Task<bool> SetStringAsync(string key, string value, TimeSpan? expiry = null);

		/// <summary>
		/// 取得字串值
		/// </summary>
		/// <param name="key">鍵</param>
		/// <returns>值</returns>
		Task<string> GetStringAsync(string key);

		/// <summary>
		/// 設置物件
		/// </summary>
		/// <typeparam name="T">物件型別</typeparam>
		/// <param name="key">鍵</param>
		/// <param name="value">值</param>
		/// <param name="expiry">過期時間</param>
		/// <returns>是否成功</returns>
		Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry = null) where T : class;

		/// <summary>
		/// 取得物件
		/// </summary>
		/// <typeparam name="T">物件型別</typeparam>
		/// <param name="key">鍵</param>
		/// <returns>物件</returns>
		Task<T> GetAsync<T>(string key) where T : class;

		/// <summary>
		/// 刪除指定鍵
		/// </summary>
		/// <param name="key">鍵</param>
		/// <returns>是否成功</returns>
		Task<bool> RemoveAsync(string key);

		/// <summary>
		/// 檢查鍵是否存在
		/// </summary>
		/// <param name="key">鍵</param>
		/// <returns>是否存在</returns>
		Task<bool> ExistsAsync(string key);
		/// <summary>
		/// 使用批量操作檢查多個鍵是否存在
		/// </summary>
		/// <param name="keys">要檢查的鍵陣列</param>
		Task<Dictionary<string, bool>> CheckKeysExistenceBatchAsync(List<string> keys);
	}
}
