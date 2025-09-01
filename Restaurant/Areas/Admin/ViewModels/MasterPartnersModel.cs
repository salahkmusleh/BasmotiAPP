using Restaurant.Models;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterPartnersModel:BaseEntity
    {
         public int MasterPartnersId { get; set; }

        public string MasterPartnersName { get; set; } = null!;

        public string? MasterPartnersLogoImageUrl { get; set; } = null!;

        public string MasterPartnersWebsiteUrl { get; set; } = null!;

      public IFormFile? File { get; set; }
    }
}
