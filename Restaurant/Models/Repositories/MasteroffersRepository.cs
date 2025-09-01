
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class MasteroffersRepository : IRepository<MasterOffers>
    {
        
        public MasteroffersRepository(AppDbContext _db)
        {
            db=_db;
        }

        private readonly AppDbContext db;

        public void Active(int Id)
        {
            var Data = Find(Id);
            Data.IsActive = !Data.IsActive;

            Data.EditDate = DateTime.Now;
            db.MasterOffers.Update(Data);
            db.SaveChanges();
        }

        public void Add(MasterOffers entity)
        {
            entity.CreateDate = DateTime.Now;
            db.MasterOffers.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterOffers entity)
        {
            var Data = Find(Id);
            Data.IsDelete = true;

            Data.EditDate= DateTime.Now;
            db.MasterOffers.Update(Data);
            db.SaveChanges();
        }

        public MasterOffers Find(int Id)
        {
           return db.MasterOffers.FirstOrDefault(a=>a.MasterOffersId == Id);
        }

        public void Update(int Id, MasterOffers entity)
        {
            entity.EditDate = DateTime.Now;
            db.MasterOffers.Update(entity);
            db.SaveChanges();   
        }

        public List<MasterOffers> View()
        {
           return db.MasterOffers.Where(a => a.IsDelete == false).ToList();
        }

        public List<MasterOffers> ViewClient()
        {
           return db.MasterOffers.Where(a => a.IsDelete == false && a.IsActive == true).ToList();
        }
    }
}
