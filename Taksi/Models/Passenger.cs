using System;
using System.Collections.Generic;

namespace Taksi.Models;

public partial class Passenger
{
    public int PassengerId { get; set; }

    public string Phone { get; set; } = null!;

    public string? PassengerName { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
