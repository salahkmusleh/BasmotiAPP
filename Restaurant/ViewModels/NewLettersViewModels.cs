using Restaurant.Models;

namespace Restaurant.ViewModels
{
    public class NewLettersViewModels
    {
        public List<MasterMenus>? ListMasterMenus { get; set; }
        public List<MasterSliders>? ListMasterSliders { get; set; }
        public SystemSettings? SystemSettings { get; set; }
        public List<MasterItemMenus>? ListMasterItemMenus { get; set; }
        public List<MasterWhatPeopleSay>? ListMasterWhatPeopleSay { get; set; }
        public MasterOffers? MasterOffers { get; set; }
        public List<MasterPartners>? ListMasterPartners { get; set; }
        public List<MasterSocialMedia>? ListMasterSocialMedia { get; set; }
        public MasterContactUs? MasterContactUs { get; set; }
        public List<MasterWorkingHours>? ListMasterWorkingHours { get; set; }
        public TransactionNewsletters? TransactionNewsletters { get; set; } = new TransactionNewsletters();
    }
}
