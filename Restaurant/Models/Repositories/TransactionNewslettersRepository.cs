
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class TransactionNewslettersRepository : IRepository<TransactionNewsletters>
    {
        public TransactionNewslettersRepository(AppDbContext _db)
        {
            db=_db;
        }

        private readonly AppDbContext db;

        public void Active(int Id)
        {
            throw new NotImplementedException();
        }

        public void Add(TransactionNewsletters entity)
        {
            entity.CreateDate = DateTime.Now;
            db.TransactionNewsletters.Add(entity);  
            db.SaveChanges();
        }

        public void Delete(int Id, TransactionNewsletters entity)
        {
            throw new NotImplementedException();
        }

        public TransactionNewsletters Find(int Id)
        {
            return db.TransactionNewsletters.FirstOrDefault(a => a.TransactionNewslettersId == Id);
        }

        public void Update(int Id, TransactionNewsletters entity)
        {
            throw new NotImplementedException();
        }

        public List<TransactionNewsletters> View()
        {
            return db.TransactionNewsletters.Where(a => a.IsDelete==false).ToList();
        }

        public List<TransactionNewsletters> ViewClient()
        {
            throw new NotImplementedException();
        }
    }
}
