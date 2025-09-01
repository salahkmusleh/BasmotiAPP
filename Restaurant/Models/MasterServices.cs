using System;
using System.Collections.Generic;

namespace Restaurant.Models;

public partial class MasterServices : BaseEntity
{
    public int MasterServicesId { get; set; }

    public string MasterServicesTitle { get; set; } = null!;

    public string MasterServicesDesc { get; set; } = null!;

    public string? MasterServicesImage { get; set; } 
}
