using System;
using System.Collections.Generic;

namespace Taksi.Models;

public partial class OrderStatusHistory
{
    public int HistoryId { get; set; }

    public int OrderId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? ChangedAt { get; set; }

    public string? Remarks { get; set; }

    public virtual Order Order { get; set; } = null!;
}
