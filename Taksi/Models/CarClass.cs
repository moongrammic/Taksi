using System;
using System.Collections.Generic;

namespace Taksi.Models;

public partial class CarClass
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!;

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();

    public virtual ICollection<Tariff> Tariffs { get; set; } = new List<Tariff>();
}
