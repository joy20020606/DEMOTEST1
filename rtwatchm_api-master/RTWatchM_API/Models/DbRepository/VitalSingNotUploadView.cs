using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class VitalSingNotUploadView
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
    /// 身份證號(AES256加密)
    /// </summary>
    public string? IdNumber { get; set; }

    /// <summary>
    /// 使用者姓名(AES256加密)
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 電話(AES256加密)
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// 0:Unknown,1:Male,2:Female(預設值)
    /// </summary>
    public int? Sex { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    public long? BirthdayTimestamp { get; set; }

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
    /// 收縮壓=A001,舒張壓=A002,脈博=A003,體溫 攝氏度=A004,體重=A005,身高=A006,BMI=A007,飯前血糖=A008,飯後血糖=A009,酒測值=A010,血氧=A011,呼吸=A012,Tinita專用模式=B001,Tinita專用性別=B002,Tinita專用年紀=B003,Tinita專用身高=B004,Tinita專用體重=B005,Tinita專用淨重=B006,Tinita專用體脂率=B007,Tinita專用體脂肪重量=B008,Tinita專用除脂肪重量=B009,Tinita專用肌肉重量=B010,Tinita專用骨頭重量=B012,Tinita專用水重量=B013,Tinita專用水重率=B014,Tinita專用BMI=B015,Tinita專用理想體重=B016,Tinita專用肥胖程度=B017,Tinita專用內臟脂肪指數=B018,Tinita專用新陳代謝(kj)=B019,Tinita專用新陳代謝(KCal)=B020,Tinita專用測理想體脂肪率=B021,Tinita專用體內年齡=B022,Tinita專用生物阻抗值(6.25Khz)=B023,Tinita專用生物阻抗值(50Khz)=B025
    /// </summary>
    public string? Key { get; set; }

    /// <summary>
    /// 量測數值(AES256加密)
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
