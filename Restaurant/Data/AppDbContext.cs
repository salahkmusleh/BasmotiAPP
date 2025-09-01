using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Restaurant.Models;

namespace Restaurant.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
                
        }

        public virtual DbSet<MasterCategoryMenus> MasterCategoryMenus { get; set; }

        public virtual DbSet<MasterItemMenus> MasterItemMenus { get; set; }

        public virtual DbSet<MasterMenus> MasterMenus { get; set; }

        public virtual DbSet<MasterOffers> MasterOffers { get; set; }

        public virtual DbSet<MasterPartners> MasterPartners { get; set; }

        public virtual DbSet<MasterServices> MasterServices { get; set; }

        public virtual DbSet<MasterSliders> MasterSliders { get; set; }

        public virtual DbSet<MasterSocialMedia> MasterSocialMedia { get; set; }

        public virtual DbSet<MasterWorkingHours> MasterWorkingHours { get; set; }

        public virtual DbSet<SystemSettings> SystemSettings { get; set; }

        public virtual DbSet<TransactionBookTables> TransactionBookTables { get; set; }

        public virtual DbSet<TransactionContactUs> TransactionContactUs { get; set; }

        public virtual DbSet<TransactionNewsletters> TransactionNewsletters { get; set; }

        public virtual DbSet<MasterContactUs> MasterContactUs { get; set; }

        public virtual DbSet<MasterWhatPeopleSay> MasterWhatPeopleSay { get; set; }

    }
}
