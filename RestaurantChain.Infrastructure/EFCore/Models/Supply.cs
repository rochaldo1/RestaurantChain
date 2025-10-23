using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Supply
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public int ProductId { get; set; }

    public int UnitId { get; set; }

    public DateOnly SupplyDate { get; set; }

    public int? Quantity { get; set; }

    public decimal? Price { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual Unit Unit { get; set; } = null!;
}
