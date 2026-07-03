using System;
using System.Collections.Generic;

namespace Taksi.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int DispatcherId { get; set; }

    public int? DriverId { get; set; }

    public int PassengerId { get; set; }

    public string AddressFrom { get; set; } = null!;

    public string AddressTo { get; set; } = null!;

    public DateTime? OrderDate { get; set; }

    public string? OrderStatus { get; set; }

    public string? PaymentType { get; set; }

    public string? PaymentStatus { get; set; }

    public decimal TotalAmount { get; set; }

    public virtual Employee Dispatcher { get; set; } = null!;

    public virtual Driver? Driver { get; set; }

    public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

    public virtual Passenger Passenger { get; set; } = null!;

    public virtual ICollection<AdditionalService> Services { get; set; } = new List<AdditionalService>();
}
