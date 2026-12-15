using System;
using System.Collections.Generic;

namespace MunchBackEnd.Models;

public partial class OrderItem
{
    public Guid Id { get; set; }

    public Guid MenuItemId { get; set; }

    public Guid OrderId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public virtual MenuItem MenuItem { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
