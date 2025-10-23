using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Unit
{
    public int Id { get; set; }

    public string UnitName { get; set; } = null!;

    public virtual ICollection<ApplicationsForDistribution> ApplicationsForDistributions { get; set; } = new List<ApplicationsForDistribution>();

    public virtual ICollection<AvailibilityInRestaurant> AvailibilityInRestaurants { get; set; } = new List<AvailibilityInRestaurant>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();
}
