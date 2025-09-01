using Restaurant.Models;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterservicesModel : BaseEntity
    {
        public int MasterServicesId { get; set; }

        public string MasterServicesTitle { get; set; } = null!;

        public string MasterServicesDesc { get; set; } = null!;

        public string? MasterServicesImage { get; set; }

        public IFormFile? File { get; set; }
    }
}
