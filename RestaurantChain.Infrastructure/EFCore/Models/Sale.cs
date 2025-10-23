using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Sale
{
    public int Id { get; set; }

    public int RestaurantId { get; set; }

    public int DishId { get; set; }

    public decimal? Price { get; set; }

    public int? Quantity { get; set; }

    public DateOnly SaleDate { get; set; }

    public virtual Dish Dish { get; set; } = null!;

    public virtual Restaurant Restaurant { get; set; } = null!;
}
