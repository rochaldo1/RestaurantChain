using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Nomenclature
{
    public int Id { get; set; }

    public int RestaurantId { get; set; }

    public int DishId { get; set; }

    public virtual Dish Dish { get; set; } = null!;

    public virtual Restaurant Restaurant { get; set; } = null!;
}
