using System;
using System.Collections.Generic;

namespace Restaurant.Models;

public partial class MasterCategoryMenus : BaseEntity
{
    public int MasterCategoryMenusId { get; set; }

    public string MasterCategoryMenusName { get; set; } = null!;

}
