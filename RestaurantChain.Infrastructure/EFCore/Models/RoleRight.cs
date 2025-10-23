using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class RoleRight
{
    public int Id { get; set; }

    public int RoleId { get; set; }

    public int MenuId { get; set; }

    public bool W { get; set; }

    public bool R { get; set; }

    public bool E { get; set; }

    public bool D { get; set; }

    public virtual Menu Menu { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
