using System;
using System.Collections.Generic;

namespace RestaurantChain.Infrastructure.EFCore.Models;

public partial class Role
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<RoleRight> RoleRights { get; set; } = new List<RoleRight>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
