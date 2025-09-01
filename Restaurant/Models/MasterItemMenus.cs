using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
namespace Restaurant.Models;

public partial class MasterItemMenus : BaseEntity
{
    public int MasterItemMenusId { get; set; }

    public int MasterCategoryMenuId { get; set; }

    public string MasterItemMenuTitle { get; set; } = null!;

    public string MasterItemMenuBreef { get; set; } = null!;

    public string MasterItemMenuDesc { get; set; } = null!;

    public double MasterItemMenuPrice { get; set; }

    public string MasterItemMenuImageUrl { get; set; } = null!; 

    public DateTime MasterItemMenuDate { get; set; }
    [ForeignKey("MasterCategoryMenuId")]
    public virtual MasterCategoryMenus? MasterCategoryMenus { get; set; }
  


}
