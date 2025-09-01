
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class MasterCategoryMenuRepository : IRepository<MasterCategoryMenus>
    {

        public MasterCategoryMenuRepository(AppDbContext _db)
        {
            db=_db;
        }

        private readonly AppDbContext db;

        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive = !Data.IsActive;

            Data.EditDate = DateTime.Now;   
            db.MasterCategoryMenus.Update(Data);
            db.SaveChanges();
            
        }

        public void Add(MasterCategoryMenus entity)
        {
            entity.CreateDate = DateTime.Now;
            db.MasterCategoryMenus.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterCategoryMenus entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            db.MasterCategoryMenus.Update(Data);    
            db.SaveChanges();
        }

        public MasterCategoryMenus Find(int Id)
        {
           return db.MasterCategoryMenus.FirstOrDefault(a => a.MasterCategoryMenusId == Id);
        }

        public void Update(int Id, MasterCategoryMenus entity)
        {
            entity.EditDate = DateTime.Now;
           db.MasterCategoryMenus.Update(entity);
            db.SaveChanges();
        }

        public List<MasterCategoryMenus> View()
        {
            return db.MasterCategoryMenus.Where(a => a.IsDelete == false).ToList();
        }

        public List<MasterCategoryMenus> ViewClient()
        {
            return db.MasterCategoryMenus.Where(a => a.IsDelete == false && a.IsActive == true).ToList();
        }
    }
}
