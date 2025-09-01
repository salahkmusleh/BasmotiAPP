using System;
using System.Collections.Generic;

namespace Restaurant.Models;

public partial class MasterOffers : BaseEntity
{
    public int MasterOffersId { get; set; }

    public string MasterOffersTitle { get; set; } 

    public string MasterOffersBreef { get; set; } 

    public string MasterOffersDesc { get; set; }

    public string? MasterOffersImageUrl { get; set; }

}
