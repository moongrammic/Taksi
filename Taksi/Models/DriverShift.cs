using System;
using System.Collections.Generic;

namespace Taksi.Models;

public partial class DriverShift
{
    public int ShiftId { get; set; }

    public int DriverId { get; set; }

    public int CarId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public virtual Car Car { get; set; } = null!;

    public virtual Driver Driver { get; set; } = null!;
}
