using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class MemberRecord
{
    /// <summary>
    /// MD5(CardId,GroupNo)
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
    /// 身份證號(AES256加密)
    /// </summary>
    public string? IdNumber { get; set; }

    /// <summary>
    /// 加入時間
    /// </summary>
    public long JoinTimestamp { get; set; }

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
    public int Sex { get; set; }

    /// <summary>
    /// 國藉
    /// </summary>
    public string? Nationality { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    public long BirthdayTimestamp { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Mail(AES256加密) 
    /// </summary>
    public string? Mail { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long? UpdateTimestamp { get; set; }

    public virtual PatientCaseRecord? PatientCaseRecord { get; set; }
}
