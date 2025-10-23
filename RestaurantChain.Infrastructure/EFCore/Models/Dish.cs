using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Dish
{
    public int Id { get; set; }

    public int GroupId { get; set; }

    public string DishName { get; set; } = null!;

    public decimal? Price { get; set; }

    public virtual GroupsOfDish Group { get; set; } = null!;

    public virtual ICollection<Nomenclature> Nomenclatures { get; set; } = new List<Nomenclature>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
