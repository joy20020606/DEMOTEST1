using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;
using System.ComponentModel.DataAnnotations;

namespace RTWatchM_API.Contracts
{
    public class AccountCreationContract
    {

        /// <summary>
        /// 登入帳號
        /// </summary>
        [Required]
        [JsonProperty("account")]
        public string Account { get; set; }

        /// <summary>
        /// 密碼
        /// </summary>
        [Required]
        [MinLength(8)]
        [JsonProperty("password")]
        public string Password { get; set; }

        /// <summary>
        ///  角色代碼
        /// </summary>
        [JsonProperty("roleId")]
        [Range((int)Roles.User, (int)Roles.Device)]
        public Roles RoleId { get; set; } = Roles.User;

        /// <summary>
        ///  使用者名稱
        /// </summary>
        [Required]
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        ///  大頭照
        /// </summary>
        [JsonProperty("icon")]
        public string Icon { get; set; }
    }

}
