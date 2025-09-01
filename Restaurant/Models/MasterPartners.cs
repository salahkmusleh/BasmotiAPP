using System;
using System.Collections.Generic;


namespace Restaurant.Models
{
    public class MasterPartners : BaseEntity
    {
        public int MasterPartnersId { get; set; }

        public string MasterPartnersName { get; set; } = null!;

        public string? MasterPartnersLogoImageUrl { get; set; } = null!;

        public string MasterPartnersWebsiteUrl { get; set; } = null!;
    }
}
