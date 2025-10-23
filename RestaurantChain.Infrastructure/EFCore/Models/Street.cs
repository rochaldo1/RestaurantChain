using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Street
{
    public int Id { get; set; }

    public string StreetName { get; set; } = null!;

    public virtual ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();

    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}
