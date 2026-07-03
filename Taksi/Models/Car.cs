using System;
using System.Collections.Generic;

namespace Taksi.Models;

public partial class Car
{
    public int CarId { get; set; }

    public int ClassId { get; set; }

    public string Model { get; set; } = null!;

    public string LicensePlate { get; set; } = null!;

    public string Color { get; set; } = null!;

    public bool IsFleetCar { get; set; }

    public virtual CarClass Class { get; set; } = null!;

    public virtual ICollection<DriverShift> DriverShifts { get; set; } = new List<DriverShift>();
}
