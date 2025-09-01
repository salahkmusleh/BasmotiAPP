using System;
using System.Collections.Generic;

namespace Restaurant.Models;

public partial class MasterMenus : BaseEntity
{
    public int MasterMenusId { get; set; }

    public string MasterMenusName { get; set; } = null!;

    public string MasterMenusUrl { get; set; } = null!;

}
