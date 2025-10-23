using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Menu
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public string ItemName { get; set; } = null!;

    public string? DllName { get; set; }

    public string? MethodName { get; set; }

    public int OrderNum { get; set; }

    public bool IsMain { get; set; }

    public virtual ICollection<Menu> InverseParent { get; set; } = new List<Menu>();

    public virtual Menu? Parent { get; set; }

    public virtual ICollection<RoleRight> RoleRights { get; set; } = new List<RoleRight>();
}
