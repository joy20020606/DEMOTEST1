using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class DeviceMeasurementView
{
    public string DeviceId { get; set; } = null!;

    public string DeviceName { get; set; } = null!;

    public long? MeasureDate { get; set; }

    public long? MeasureTime { get; set; }

    public long Count { get; set; }
}
