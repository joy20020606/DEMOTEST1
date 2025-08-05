using Newtonsoft.Json;
using RTWatchM_API.Utils;
using System.ComponentModel.DataAnnotations;

namespace RTWatchM_API.Contracts
{
    public class PatientCaseRecordUpdateContract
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
        /// 結案日
        /// </summary>
        [JsonProperty("caseCloseTimestamp")]
        [Required(ErrorMessage = "必須提供結案日欄位資訊")]
        public long CaseCloseDate { get; set; }


    }
}
