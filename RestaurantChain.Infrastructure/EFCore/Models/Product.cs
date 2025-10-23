using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Product
{
    public int Id { get; set; }

    public int UnitId { get; set; }

    public string ProductName { get; set; } = null!;

    public int? Quantity { get; set; }

    public decimal? Price { get; set; }

    public virtual ICollection<ApplicationsForDistribution> ApplicationsForDistributions { get; set; } = new List<ApplicationsForDistribution>();

    public virtual ICollection<AvailibilityInRestaurant> AvailibilityInRestaurants { get; set; } = new List<AvailibilityInRestaurant>();

    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();

    public virtual Unit Unit { get; set; } = null!;
}
