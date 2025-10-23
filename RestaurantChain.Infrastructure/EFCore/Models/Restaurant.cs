using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Restaurant
{
    public int Id { get; set; }

    public int StreetId { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public string DirectorName { get; set; } = null!;

    public string DirectorLastName { get; set; } = null!;

    public string DirectorSurname { get; set; } = null!;

    public string RestaurantName { get; set; } = null!;

    public virtual ICollection<ApplicationsForDistribution> ApplicationsForDistributions { get; set; } = new List<ApplicationsForDistribution>();

    public virtual ICollection<AvailibilityInRestaurant> AvailibilityInRestaurants { get; set; } = new List<AvailibilityInRestaurant>();

    public virtual ICollection<Nomenclature> Nomenclatures { get; set; } = new List<Nomenclature>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual Street Street { get; set; } = null!;
}
