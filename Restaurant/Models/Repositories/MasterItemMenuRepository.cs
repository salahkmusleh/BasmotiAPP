
using Microsoft.EntityFrameworkCore;
using Restaurant.Data;
using System.Linq;

namespace Restaurant.Models.Repositories
{
    public class MasterItemMenuRepository : IRepository<MasterItemMenus>
    {
        private readonly AppDbContext Db;
        public MasterItemMenuRepository(AppDbContext _db )
        {
            Db=_db;
        }


        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive = !Data.IsActive;

            Data.EditDate = DateTime.Now;
            Db.MasterItemMenus.Update(Data);
            Db.SaveChanges();
        }

        public void Add(MasterItemMenus entity)
        {
            entity.CreateDate = DateTime.Now;
            Db.MasterItemMenus.Add(entity);
            Db.SaveChanges();   
        }

        public void Delete(int Id, MasterItemMenus entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            Db.MasterItemMenus.Update(Data);
            Db.SaveChanges();
        }

        public MasterItemMenus Find(int Id)
        {
            return Db.MasterItemMenus.SingleOrDefault(x => x.MasterItemMenusId == Id);
        }

        public void Update(int Id, MasterItemMenus entity)
        {
            entity.EditDate = DateTime.Now;
            Db.MasterItemMenus.Update(entity);
            Db.SaveChanges();
        }

        public List<MasterItemMenus> View()
        {
            return Db.MasterItemMenus
            .Include(x => x.MasterCategoryMenus)
            .Where(x => x.IsDelete == false)
            .ToList();
        }

        public List<MasterItemMenus> ViewClient()
        {
            return Db.MasterItemMenus.Where(x => x.IsDelete == false && x.IsActive == true).ToList();
        }
    }
}
