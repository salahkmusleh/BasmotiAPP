
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class SystemSettingsRepository : IRepository<SystemSettings>
    {

        public SystemSettingsRepository(AppDbContext _db)
        {
            db=_db;
        }

       private readonly AppDbContext db;

        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive = !Data.IsActive;

            Data.EditDate = DateTime.Now;   
            db.SystemSettings.Update(Data);
            db.SaveChanges();
        }

        public void Add(SystemSettings entity)
        {
            entity.CreateDate = DateTime.Now;
            db.SystemSettings.Add(entity);
            db.SaveChanges() ;  
        }

        public void Delete(int Id, SystemSettings entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            db.SystemSettings.Update(Data);
            db.SaveChanges();
        }

        public SystemSettings Find(int Id)
        {
            return db.SystemSettings.FirstOrDefault(a => a.SystemSettingsId == Id);
        }

        public void Update(int Id, SystemSettings entity)
        {
            entity.EditDate = DateTime.Now;
            db.SystemSettings.Update(entity);
            db.SaveChanges();
        }

        public List<SystemSettings> View()
        {
            return db.SystemSettings.Where(a=> a.IsDelete==false).ToList();
        }

        public List<SystemSettings> ViewClient()
        {
            return db.SystemSettings.Where(a => a.IsDelete==false && a.IsActive == true).ToList();
        }
    }
}
