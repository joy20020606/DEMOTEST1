using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class Measure
{
    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<VitalSignLimitRecord> VitalSignLimitRecords { get; set; } = new List<VitalSignLimitRecord>();

    public virtual ICollection<VitalSignLimitType> VitalSignLimitTypes { get; set; } = new List<VitalSignLimitType>();
}
