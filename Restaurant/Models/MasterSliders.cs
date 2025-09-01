using System;
using System.Collections.Generic;

namespace Restaurant.Models;

public partial class MasterSliders : BaseEntity
{
    public int MasterSlidersId { get; set; }

    public string MasterSlidersTitle { get; set; } = null!;

    public string MasterSlidersBreef { get; set; } = null!;

    public string MasterSlidersDesc { get; set; } = null!;

    public string? MasterSlidersImageUrl { get; set; } 
}
