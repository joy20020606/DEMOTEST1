using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class Account
{
    /// <summary>
    /// 使用Account進行 MD5 Hash
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 登入帳號 進行 AES256加密
    /// </summary>
    public string Account1 { get; set; } = null!;

    /// <summary>
    /// 密碼 進行md5 加密
    /// </summary>
    public string Password { get; set; } = null!;

    /// <summary>
    /// 角色代碼 0:User,1:Admin,2:Manage,3:Device
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// 使用者名稱 進行AES256加密
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 大頭照Base64
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
