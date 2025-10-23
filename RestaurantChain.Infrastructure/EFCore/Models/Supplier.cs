using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Supplier
{
    public int Id { get; set; }

    public int StreetId { get; set; }

    public int BankId { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public string SupervisorName { get; set; } = null!;

    public string SupervisorLastName { get; set; } = null!;

    public string SupervisorSurname { get; set; } = null!;

    public string SupplierName { get; set; } = null!;

    public string CurrentAccount { get; set; } = null!;

    public string Tin { get; set; } = null!;

    public virtual Bank Bank { get; set; } = null!;

    public virtual Street Street { get; set; } = null!;

    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();
}
