using Restaurant.Models;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterOfferModel : BaseEntity
    {
        public int MasterOffersId { get; set; }

        public string MasterOffersTitle { get; set; } = null!;

        public string MasterOffersBreef { get; set; } = null!;

        public string MasterOffersDesc { get; set; } = null!;

        public string? MasterOffersImageUrl { get; set; }

        public IFormFile? File { get; set; }
    }
}
