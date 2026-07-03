using System;
using System.Collections.Generic;

namespace Taksi.Models;

public partial class Tariff
{
    public int TariffId { get; set; }

    public int ClassId { get; set; }

    public decimal BasePrice { get; set; }

    public decimal PricePerKm { get; set; }

    public decimal PricePerMinute { get; set; }

    public virtual CarClass Class { get; set; } = null!;
}
