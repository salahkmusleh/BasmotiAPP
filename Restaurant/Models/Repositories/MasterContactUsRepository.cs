
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class MasterContactUsRepository : IRepository<MasterContactUs>
    {
        private readonly AppDbContext db;

        public MasterContactUsRepository(AppDbContext _db)
        {
            db = _db;
        }
        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive = !Data.IsActive;

            Data.CreateDate = DateTime.Now;
            db.MasterContactUs.Update(Data);
            db.SaveChanges();
        }

        public void Add(MasterContactUs entity)
        {
            entity.CreateDate = DateTime.Now;
            db.MasterContactUs.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterContactUs entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            db.MasterContactUs.Update(Data);
            db.SaveChanges();
        }

        public MasterContactUs Find(int Id)
        {
            return db.MasterContactUs.SingleOrDefault(x => x.MasterContactUsId == Id);
        }

        public void Update(int Id, MasterContactUs entity)
        {
            entity.EditDate = DateTime.Now;
            db.MasterContactUs.Update(entity);
            db.SaveChanges();
        }

        public List<MasterContactUs> View()
        {
            return db.MasterContactUs.Where(a => a.IsDelete == false).ToList();
        }

        public List<MasterContactUs> ViewClient()
        {
            return db.MasterContactUs.Where(a => a.IsDelete == false && a.IsActive == true).ToList();
        }
    }
}
