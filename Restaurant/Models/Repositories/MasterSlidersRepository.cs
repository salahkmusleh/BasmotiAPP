using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class MasterSlidersRepository : IRepository<MasterSliders>
    {
        public MasterSlidersRepository(AppDbContext _db)
        {
           db=_db;
        }

        private readonly AppDbContext db;

        public void Add(MasterSliders entity)
        {
            entity.CreateDate = DateTime.Now;
            db.MasterSliders.Add(entity);
            db.SaveChanges();
        }

        public void Update(int Id, MasterSliders entity)
        {
            entity.EditDate = DateTime.Now;
            db.MasterSliders.Update(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterSliders entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            db.MasterSliders.Update(Data);
            db.SaveChanges();
        }

        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive =!Data.IsActive;

            Data.EditDate = DateTime.Now;
            db.MasterSliders.Update(Data);
            db.SaveChanges();
        }

        public List<MasterSliders> View()
        {
            return db.MasterSliders.Where(a => a.IsDelete == false).ToList();
        }

        public MasterSliders Find(int Id)
        {
            return db.MasterSliders.FirstOrDefault(a => a.MasterSlidersId == Id);
        }

        public List<MasterSliders> ViewClient()
        {
            return db.MasterSliders.Where(a => a.IsDelete == false && a.IsActive == true).ToList();
        }
    }
}
