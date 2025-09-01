using Restaurant.Models;

namespace Restaurant.ViewModels
{
    public class HomeViewModel
    {
        public List<MasterMenus>? ListMasterMenus { get; set; }
        public List<MasterSliders>? ListMasterSliders { get; set; }
        public SystemSettings? SystemSettings { get; set; }
        public List<MasterItemMenus>? ListMasterItemMenus { get; set; }
        public List<MasterCategoryMenus>? ListMasterCategoryMenus { get; set; }
        public TransactionBookTables? TransactionBookTables { get; set; }
        public List<MasterWhatPeopleSay>? ListMasterWhatPeopleSay { get; set; }
        public MasterOffers? MasterOffers { get; set; }
        public List<MasterPartners>? ListMasterPartners { get; set; }
        public List<MasterSocialMedia>? ListMasterSocialMedia { get; set; }
        public MasterContactUs? MasterContactUs { get; set; }
        public List<MasterWorkingHours>? ListMasterWorkingHours { get; set; }
        public TransactionNewsletters? TransactionNewsletters { get; set; }
        public TransactionContactUs? TransactionContactUs { get; set; }
        public List<MasterServices>? ListMasterServices { get; set; }
        public MasterItemMenus? MasterItemMenus { get; set; }
    }
}
