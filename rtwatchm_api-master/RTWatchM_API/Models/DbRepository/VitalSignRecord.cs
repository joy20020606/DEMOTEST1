using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class VitalSignRecord
{
    /// <summary>
    /// MD5(CardId,GroupNo,MeasureTime)
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 卡片代碼(AES256加密)
    /// </summary>
    public string CardId { get; set; } = null!;

    /// <summary>
    /// 群組代碼
    /// </summary>
    public string GroupNo { get; set; } = null!;

    /// <summary>
    /// MD5(CardId&amp;GroupNo)
    /// </summary>
    public string MemberId { get; set; } = null!;

    /// <summary>
    /// 量測時間
    /// </summary>
    public long MeasureTimestamp { get; set; }

    /// <summary>
    /// 0=血壓, 1=血糖, 2=體脂, 3=體溫，4=酒測,5=身高體重計,99=手動輸入
    /// </summary>
    public int VitalSignType { get; set; }

    /// <summary>
    /// 量測設備代碼 Omron9020 = 1,ParamaFT205 = 2,KonghoHW3050 = 3,Nagata = 4,Microlife = 5,BionimeGM700SB = 6,InBody = 7,Tanita430 = 8,Tanita780 = 9,Tanita420 = 10,Omron9030 = 11,NagataBaby = 12,ForaGD40 = 13,Seca = 14,AlcoLifeAP4020 = 15,ForaIR42 = 16, Manual = 99
    /// </summary>
    public int DeviceCode { get; set; }

    /// <summary>
    /// 網卡資訊
    /// </summary>
    public string MacAddress { get; set; } = null!;

    /// <summary>
    /// 經度
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// 緯度
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// 8:上傳成功,9:未上傳, 7:上傳失敗
    /// </summary>
    public int UploadState { get; set; }

    /// <summary>
    /// 量測資料來源
    /// </summary>
    public string? SourceClient { get; set; }

    /// <summary>
    /// 照護記錄
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual ICollection<VitalSignDetail> VitalSignDetails { get; set; } = new List<VitalSignDetail>();
}
