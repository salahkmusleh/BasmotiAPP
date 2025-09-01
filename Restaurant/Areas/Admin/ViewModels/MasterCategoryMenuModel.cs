using Restaurant.Models;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterCategoryMenuModel
    {
        public int MasterCategoryMenusId { get; set; }

        public string MasterCategoryMenusName { get; set; } = null!;

        public List<MasterCategoryMenus> MasterCategoriesList { get; set; }
    }
}
