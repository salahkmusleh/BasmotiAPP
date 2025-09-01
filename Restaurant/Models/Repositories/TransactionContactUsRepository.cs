
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class TransactionContactUsRepository : IRepository<TransactionContactUs>
    {
        public TransactionContactUsRepository(AppDbContext _db)
        {
            db=_db;
        }

        private readonly AppDbContext db;

        public void Active(int Id)
        {
            throw new NotImplementedException();
        }

        public void Add(TransactionContactUs entity)
        {
            entity.CreateDate = DateTime.Now;
            db.TransactionContactUs.Add(entity);
            db.SaveChanges();   
        }

        public void Delete(int Id, TransactionContactUs entity)
        {
            throw new NotImplementedException();
        }

        public TransactionContactUs Find(int Id)
        {
            return db.TransactionContactUs.FirstOrDefault(a => a.TransactionContactUsId == Id);
        }

        public void Update(int Id, TransactionContactUs entity)
        {
            throw new NotImplementedException();
        }

        public List<TransactionContactUs> View()
        {
            return db.TransactionContactUs.Where(a => a.IsDelete == false).ToList();
        }

        public List<TransactionContactUs> ViewClient()
        {
            throw new NotImplementedException();
        }
    }
}
