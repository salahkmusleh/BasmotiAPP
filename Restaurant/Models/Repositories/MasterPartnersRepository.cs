
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class MasterPartnersRepository : IRepository<MasterPartners>
    {

        public MasterPartnersRepository(AppDbContext _db)
        {
            db=_db;
        }

        private readonly AppDbContext db;

        public void Active(int Id)
        {
            var data = Find(Id);
            data.IsActive = !data.IsActive;

            data.EditDate = DateTime.Now;
            db.MasterPartners.Update(data);
            db.SaveChanges();
        }

        public void Add(MasterPartners entity)
        {
            entity.CreateDate = DateTime.Now;
            db.MasterPartners.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterPartners entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate = DateTime.Now;
            db.MasterPartners.Update(Data);
            db.SaveChanges();
        }

        public MasterPartners Find(int Id)
        {
            return db.MasterPartners.FirstOrDefault(a => a.MasterPartnersId == Id);
        }

        public void Update(int Id, MasterPartners entity)
        {
            entity.EditDate = DateTime.Now;
            db.MasterPartners.Update(entity);
            db.SaveChanges();
        }

        public List<MasterPartners> View()
        {
            return db.MasterPartners.Where(a => a.IsDelete == false).ToList();
        }

        public List<MasterPartners> ViewClient()
        {
            return db.MasterPartners.Where(a => a.IsDelete == false && a.IsActive == true).ToList();
        }
    }
}
