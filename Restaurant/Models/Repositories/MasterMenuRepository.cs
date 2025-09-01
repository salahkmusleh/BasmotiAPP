
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class MasterMenuRepository : IRepository<MasterMenus>
    {
        private readonly AppDbContext db;

        public MasterMenuRepository(AppDbContext _db)
        {
            db = _db;
        }
        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive = !Data.IsActive;

            Data.EditDate = DateTime.Now;
            db.MasterMenus.Update(Data);
            db.SaveChanges();

        }

        public void Add(MasterMenus entity)
        {
            entity.CreateDate = DateTime.Now;
            db.MasterMenus.Add(entity);
            db.SaveChanges();

        }

        public void Delete(int Id, MasterMenus entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            db.MasterMenus.Update(Data);
            db.SaveChanges();
        }

        public MasterMenus Find(int Id)
        {
            return db.MasterMenus.SingleOrDefault(x => x.MasterMenusId == Id);
        }

        public void Update(int Id, MasterMenus entity)
        {
            entity.EditDate = DateTime.Now;
            db.MasterMenus.Update(entity);
            db.SaveChanges();
        }

        public List<MasterMenus> View()
        {
            return db.MasterMenus.Where(x => x.IsDelete == false).ToList();
        }

        public List<MasterMenus> ViewClient()
        {
            return db.MasterMenus.Where(x => x.IsDelete == false && x.IsActive == true).ToList();

        }
    }
}
