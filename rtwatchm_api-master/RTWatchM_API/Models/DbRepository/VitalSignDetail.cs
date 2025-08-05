using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class VitalSignDetail
{
    /// <summary>
    /// 量測id(MD5)
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 收縮壓=A001,舒張壓=A002,脈博=A003,體溫 攝氏度=A004,體重=A005,身高=A006,BMI=A007,飯前血糖=A008,飯後血糖=A009,酒測值=A010,血氧=A011,呼吸=A012,Tinita專用模式=B001,Tinita專用性別=B002,Tinita專用年紀=B003,Tinita專用身高=B004,Tinita專用體重=B005,Tinita專用淨重=B006,Tinita專用體脂率=B007,Tinita專用體脂肪重量=B008,Tinita專用除脂肪重量=B009,Tinita專用肌肉重量=B010,Tinita專用骨頭重量=B012,Tinita專用水重量=B013,Tinita專用水重率=B014,Tinita專用BMI=B015,Tinita專用理想體重=B016,Tinita專用肥胖程度=B017,Tinita專用內臟脂肪指數=B018,Tinita專用新陳代謝(kj)=B019,Tinita專用新陳代謝(KCal)=B020,Tinita專用測理想體脂肪率=B021,Tinita專用體內年齡=B022,Tinita專用生物阻抗值(6.25Khz)=B023,Tinita專用生物阻抗值(50Khz)=B025
    /// </summary>
    public string Key { get; set; } = null!;

    /// <summary>
    /// 量測數值(AES256加密)
    /// </summary>
    public string Value { get; set; } = null!;

    public virtual VitalSignRecord IdNavigation { get; set; } = null!;
}
