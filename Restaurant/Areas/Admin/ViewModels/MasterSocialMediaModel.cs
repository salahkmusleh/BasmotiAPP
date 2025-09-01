using Restaurant.Models;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterSocialMediaModel : BaseEntity
    {
        public int MasterSocialMediaId { get; set; }

        public string? MasterSocialMediaImageUrl { get; set; } = null!;

        public string MasterSocialMediaUrl { get; set; } 

        public IFormFile? File { get; set; }
    }
}
