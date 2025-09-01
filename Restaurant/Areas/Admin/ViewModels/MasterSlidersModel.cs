using Restaurant.Models;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterSlidersModel : BaseEntity
    {
        public int MasterSlidersId { get; set; }

        public string MasterSlidersTitle { get; set; } = null!;

        public string MasterSlidersBreef { get; set; } = null!;

        public string MasterSlidersDesc { get; set; } = null!;

        public string? MasterSlidersImageUrl { get; set; }

        public IFormFile? File { get; set; }
    }
}
