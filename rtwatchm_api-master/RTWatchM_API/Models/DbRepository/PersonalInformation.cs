using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class PersonalInformation
{
    /// <summary>
    /// MD5(CardId,GroupNo)	
    /// </summary>
    public string Id { get; set; } = null!;

    public string LicenseContent { get; set; } = null!;

    public long CreateTimestamp { get; set; }
}
