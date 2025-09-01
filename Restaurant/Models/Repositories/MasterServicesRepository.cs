
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class MasterServicesRepository : IRepository<MasterServices>
    {

        public MasterServicesRepository(AppDbContext _db)
        {
            db=_db;
        }

        private readonly AppDbContext db;

        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive = !Data.IsActive; 

            Data.EditDate = DateTime.Now;
            db.MasterServices.Update(Data);
            db.SaveChanges();
        }

        public void Add(MasterServices entity)
        {
            entity.CreateDate = DateTime.Now;
            db.MasterServices.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterServices entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            db.MasterServices.Update(Data);
            db.SaveChanges();

        }

        public MasterServices Find(int Id)
        {
            return db.MasterServices.FirstOrDefault(a => a.MasterServicesId == Id);
        }

        public void Update(int Id, MasterServices entity)
        {
            entity.EditDate = DateTime.Now;
            db.MasterServices.Update(entity);
            db.SaveChanges();
        }

        public List<MasterServices> View()
        {
            return db.MasterServices.Where(a => a.IsDelete == false).ToList();
        }

        public List<MasterServices> ViewClient()
        {
            return db.MasterServices.Where(a => a.IsDelete == false && a.IsActive == true).ToList();
        }
    }
}
