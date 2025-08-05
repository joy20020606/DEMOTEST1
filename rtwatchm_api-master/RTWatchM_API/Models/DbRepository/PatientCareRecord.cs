using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

/// <summary>
/// 病人照護紀錄
/// </summary>
public partial class PatientCareRecord
{
    /// <summary>
    /// MD5(CardId,GroupNo,MaintainTime)
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 卡號/病歷號(AES256)
    /// </summary>
    public string CardId { get; set; } = null!;

    /// <summary>
    /// 群組代碼
    /// </summary>
    public string GroupNo { get; set; } = null!;

    /// <summary>
    /// 紀錄時間
    /// </summary>
    public long RecordTimestamp { get; set; }

    /// <summary>
    /// 維護人員
    /// </summary>
    public string Maintainer { get; set; } = null!;

    /// <summary>
    /// 0=個管師,1=醫師
    /// </summary>
    public int MaintainRole { get; set; }

    /// <summary>
    /// 1=例行性電訪或家訪,2=專業人員訪視,3=量測值異常,4=逾時未回傳,5=檢驗異常,6=急診關懷,7=住院關懷,8=緊急處理,9=生理量測裝機,10=視訊應用,11=電郵,12=郵寄,13=設備故障,14=系統更新,15=簡訊,16=生活資源事宜,17=社區定點服務,18=機構住民訪視,19=門診協助,20=藥事安全,21=遠距衛教,22=視訊諮詢服務,23=視訊探視服務,24=遠距會診及照會,25=收案,26=結案,27=轉案,28=評估,29=生理量測,30=CallCenter,31=其它,32=電訪,33=家訪,34=來電處理,35=一般記錄
    /// </summary>
    public int? MaintainMethod { get; set; }

    /// <summary>
    /// 內容
    /// </summary>
    public string Content { get; set; } = null!;

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
