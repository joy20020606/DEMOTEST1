using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Contracts;

namespace RTWatchM_API.Contracts
{
    public class AccountContract : ContractBase
    {
        /// <summary>
        ///  會員 ID, 使用Account進行 MD5 Hash
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// 登入帳號 進行 AES256加密
        /// </summary>
        [JsonProperty("account")]
        public string Account { get; set; }

        /// <summary>
        ///  角色代碼 0:User,1:Admin,2:Manage,3:Device
        /// </summary>
        [JsonProperty("roleId")]
        public int RoleId { get; set; }

        /// <summary>
        ///  使用者名稱 進行AES256加密
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        ///  大頭照Base64
        /// </summary>
        [JsonProperty("icon")]
        public string Icon { get; set; }
    }
}
