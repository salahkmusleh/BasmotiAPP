
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class MasterWorkingHoursRepository : IRepository<MasterWorkingHours>
    {

        public MasterWorkingHoursRepository(AppDbContext _db)
        {
            db=_db;
        }

        private readonly AppDbContext db;

        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive = !Data.IsActive; 

            Data.EditDate = DateTime.Now;   
            db.MasterWorkingHours.Update(Data);
            db.SaveChanges();   
        }

        public void Add(MasterWorkingHours entity)
        {
            entity.CreateDate = DateTime.Now;
            db.MasterWorkingHours.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterWorkingHours entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            db.MasterWorkingHours.Update(Data);
            db.SaveChanges();
        }

        public MasterWorkingHours Find(int Id)
        {
          return  db.MasterWorkingHours.FirstOrDefault(a => a.MasterWorkingHoursId == Id);
        }

        public void Update(int Id, MasterWorkingHours entity)
        {
            entity.EditDate = DateTime.Now;
            db.MasterWorkingHours.Update(entity);
            db.SaveChanges();
        }

        public List<MasterWorkingHours> View()
        {
           return db.MasterWorkingHours.Where(a=> a.IsDelete == false).ToList();
        }

        public List<MasterWorkingHours> ViewClient()
        {
            return db.MasterWorkingHours.Where(a => a.IsDelete == false && a.IsActive==true).ToList();
        }
    }
}
