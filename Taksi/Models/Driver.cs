using System;
using System.Collections.Generic;

namespace Taksi.Models;

public partial class Driver
{
    public int DriverId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string LicenseNumber { get; set; } = null!;

    public bool? IsActive { get; set; }

    public virtual ICollection<DriverShift> DriverShifts { get; set; } = new List<DriverShift>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
