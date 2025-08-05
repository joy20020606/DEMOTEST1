namespace RTWatchM_API.Enums
{
    /// <summary>
    /// 生理訊號型別 <see cref="BloodPressure"/>=0,<see cref="BloodSugar"/>=1,<see cref="Tanita"/>=2,<see cref="BodyTemperature"/>=3,<see cref="Alcohol"/>=4,<see cref="BodyHW"/>=5
    /// </summary>
    public enum VitalSignType
    {
        /// <summary>
        /// 血壓
        /// </summary>
        BloodPressure = 0,

        /// <summary>
        /// 血糖
        /// </summary>
        BloodSugar = 1,

        /// <summary>
        /// Tanita 體脂
        /// </summary>
        Tanita = 2,
        /// <summary>
        /// 體溫
        /// </summary>
        BodyTemperature = 3,
        /// <summary>
        /// 酒測
        /// </summary>
        Alcohol = 4,
        /// <summary>
        /// 身高體重計
        /// </summary>
        BodyHW = 5,

        /// <summary>
        /// 手動輸入
        /// </summary>
        Manual = 99,
    }
}