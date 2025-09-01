using Restaurant.Models;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterItemMenuModel : BaseEntity
    {
        public int MasterItemMenusId { get; set; }

        public int MasterCategoryMenuId { get; set; }

        public string MasterItemMenuTitle { get; set; }

        public string MasterItemMenuBreef { get; set; }

        public string MasterItemMenuDesc { get; set; }

        public double MasterItemMenuPrice { get; set; }

        public IFormFile? File { get; set; }

        public string? MasterItemMenuImageUrl { get; set; }

        public DateTime MasterItemMenuDate { get; set; }

        public List<MasterCategoryMenus>? Categories { get; set; }
        public MasterCategoryMenus? MasterCategoryMenus { get; set; }
    }
}