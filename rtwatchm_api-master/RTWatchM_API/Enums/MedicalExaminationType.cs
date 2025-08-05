using System.ComponentModel;
using Newtonsoft.Json;
namespace RTWatchM_API.Enums
{
    /// <summary>
    /// 醫療檢查類型 0:ECG, 1:xray, 2:Ultrasound, 3:EMR(緊急醫療救護), 4:BODYCOMP(身體組成)
    /// </summary>
    public enum MedicalExaminationType
    {
        /// <summary>
        /// 心電圖
        /// </summary>
        [Description("ECG")]
        ECG = 0,
        /// <summary>
        /// X光
        /// </summary>
        [Description("xRay")]
        XRay = 1,
        /// <summary>
        /// 超音波
        /// </summary>
        [Description("ultrasound")]
        Ultrasound = 2,
        /// <summary>
        /// 緊急醫療救護
        /// </summary>
        [Description("EMR")]
        EMR = 3,
        /// <summary>
        /// 身體組成
        /// </summary>
        [Description("bodyComposition")]
        BodyComposition = 4,
        /// <summary>
        /// 緊急醫療救護
        /// </summary>
        [Description("Other")]
        Other = 5,
    }
}