
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class MasterSocialMediaRepository : IRepository<MasterSocialMedia>
    {

        public MasterSocialMediaRepository(AppDbContext _db)
        {
            db=_db;
        }

        private readonly AppDbContext db;

        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive = !Data.IsActive;

            Data.EditDate = DateTime.Now;   
            db.MasterSocialMedia.Update(Data);
            db.SaveChanges();
        }

        public void Add(MasterSocialMedia entity)
        {
            entity.CreateDate = DateTime.Now;
            db.MasterSocialMedia.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterSocialMedia entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            db.MasterSocialMedia.Update(Data);
            db.SaveChanges();
        }

        public MasterSocialMedia Find(int Id)
        {
           return db.MasterSocialMedia.FirstOrDefault(a => a.MasterSocialMediaId == Id);
        }

        public void Update(int Id, MasterSocialMedia entity)
        {
            entity.EditDate = DateTime.Now;
            db.MasterSocialMedia.Update(entity);
            db.SaveChanges();
        }

        public List<MasterSocialMedia> View()
        {
            return db.MasterSocialMedia.Where(a => a.IsDelete == false).ToList();
        }

        public List<MasterSocialMedia> ViewClient()
        {
            return db.MasterSocialMedia.Where(a => a.IsDelete == false && a.IsActive == true).ToList();
        }
    }
}
