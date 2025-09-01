
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class MasterWhatpeoplesayRepository : IRepository<MasterWhatPeopleSay>
    {
        private readonly AppDbContext db;

        public MasterWhatpeoplesayRepository(AppDbContext _db)
        {
            db = _db;
        }
        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive = !Data.IsActive;

            Data.EditDate = DateTime.Now;
            db.MasterWhatPeopleSay.Update(Data);
            db.SaveChanges();
        }

        public void Add(MasterWhatPeopleSay entity)
        {
            entity.CreateDate = DateTime.Now;
            db.MasterWhatPeopleSay.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterWhatPeopleSay entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            db.MasterWhatPeopleSay.Update(Data);
            db.SaveChanges();
        }

        public MasterWhatPeopleSay Find(int Id)
        {
            return db.MasterWhatPeopleSay.FirstOrDefault(a => a.MasterWhatPeopleSayId == Id);
        }

        public void Update(int Id, MasterWhatPeopleSay entity)
        {
            entity.EditDate = DateTime.Now;
            db.MasterWhatPeopleSay.Update(entity);
            db.SaveChanges();
        }

        public List<MasterWhatPeopleSay> View()
        {
            return db.MasterWhatPeopleSay.Where(a => a.IsDelete == false).ToList();
        }

        public List<MasterWhatPeopleSay> ViewClient()
        {
            return db.MasterWhatPeopleSay.Where(a => a.IsDelete == false && a.IsActive == true).ToList();
        }
    }
}
