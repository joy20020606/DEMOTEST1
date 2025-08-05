using Hanson.Common.Utils;
using System.ComponentModel;

namespace RTWatchM_API.Enums
{
    public enum MeasureCode
    {
        /// <summary>
        /// 收縮壓
        /// </summary>
        [Description("A001")]
        SystolicBloodPressure,
        /// <summary>
        /// 舒張壓
        /// </summary>
        [Description("A002")]
        DiastolicBloodPressure,
        /// <summary>
        /// 脈博
        /// </summary>
        [Description("A003")]
        Pulse,
        /// <summary>
        /// 飯前血糖
        /// </summary>
        [Description("A008")]
        BeforeSugar,
        /// <summary>
        /// 飯後血糖
        /// </summary>
        [Description("A009")]
        AfterSugar,
        /// <summary>
        /// 糖化血色素 (HbA1c) - 個管平台
        /// </summary>
        [Description("P001")]
        HbA1c,
        /// <summary>
        /// 總膽固醇 (Chol) - 個管平台
        /// </summary>
        [Description("P002")]
        Cholesterol,
        /// <summary>
        /// 高密度脂蛋白膽固醇 (HDL-C) - 個管平台
        /// </summary>
        [Description("P003")]
        HDL,
        /// <summary>
        /// 低密度脂蛋白膽固醇 (LDL-C) - 個管平台
        /// </summary>
        [Description("P004")]
        LDL,
        /// <summary>
        /// 三酸甘油脂 (TG) - 個管平台
        /// </summary>
        [Description("P005")]
        Triglyceride,
        /// <summary>
        /// 肝功能-谷丙轉氨酶 (GPT) - 個管平台
        /// </summary>
        [Description("P006")]
        GPT,
        /// <summary>
        /// 微量白蛋白/肌酸酐比值 (A/C ratio) - 個管平台
        /// </summary>
        [Description("P007")]
        ACRatio,
        /// <summary>
        /// 尿素氮 (BUN) - 個管平台
        /// </summary>
        [Description("P008")]
        BUN,
        /// <summary>
        /// 肌酸酐 (Cr) - 個管平台
        /// </summary>
        [Description("P009")]
        Creatinine,
        /// <summary>
        /// 尿酸 (UA) - 個管平台
        /// </summary>
        [Description("P010")]
        UricAcid
    }
}