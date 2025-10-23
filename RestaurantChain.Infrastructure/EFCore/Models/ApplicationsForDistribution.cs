using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class ApplicationsForDistribution
{
    public int Id { get; set; }

    public int RestaurantId { get; set; }

    public int ProductId { get; set; }

    public int UnitId { get; set; }

    public DateOnly ApplicationDate { get; set; }

    public int? Quantity { get; set; }

    public decimal? Price { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Restaurant Restaurant { get; set; } = null!;

    public virtual Unit Unit { get; set; } = null!;
}
