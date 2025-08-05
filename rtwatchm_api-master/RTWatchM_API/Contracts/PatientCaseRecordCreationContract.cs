using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Utils;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace RTWatchM_API.Contracts
{
    /// <summary>
    ///  PatientCaseCreation
    /// </summary>
    public class PatientCaseRecordCreationContract
    {
        /// <summary>
        /// ID
        /// </summary>
        [JsonIgnore]
        public string Id => CommonUtils.GetHashId(CardId, Program.GetGroupNo());

        /// <summary>
        /// 卡號 / 病歷號
        /// </summary>
        [JsonProperty("cardId")]
        [Required(ErrorMessage = "必須提供病歷號欄位資訊")]
        public string CardId { get; set; }

        /// <summary>
        /// 醫師姓名
        /// </summary>
        [JsonProperty("doctor")]
        [Required(ErrorMessage = "必須提供醫師姓名欄位資訊")]
        public string AdmittingDoctor { get; set; }

        /// <summary>
        /// 收案日
        /// </summary>
        [JsonProperty("caseOpenTimestamp")]
        [Required(ErrorMessage = "必須提供收案日欄位資訊")]
        public long CaseOpenDate { get; set; }

        /// <summary>
        /// 建檔時間
        /// </summary>
        [JsonIgnore]
        public long CreateTimestamp { get; set; } = DateTime.Now.ToUnixTimestamp();

        /// <summary>
        /// 更新時間
        /// </summary>
        [JsonIgnore]
        public long UpdateTimestamp { get; set; } = DateTime.Now.ToUnixTimestamp();



    }
}
