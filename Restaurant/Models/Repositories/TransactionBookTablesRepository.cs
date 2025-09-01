
using Restaurant.Data;

namespace Restaurant.Models.Repositories
{
    public class TransactionBookTablesRepository : IRepository<TransactionBookTables>
    {
        public TransactionBookTablesRepository(AppDbContext _db)
        {
           db=_db;
        }

        public AppDbContext db { get; }

        public void Active(int Id)
        {
            throw new NotImplementedException();
        }

        public void Add(TransactionBookTables entity)
        {
            entity.CreateDate = DateTime.Now;
            db.TransactionBookTables.Add(entity);
            db.SaveChanges();

        }

        public void Delete(int Id, TransactionBookTables entity)
        {
            throw new NotImplementedException();
        }

        public TransactionBookTables Find(int Id)
        {
            return db.TransactionBookTables.FirstOrDefault(a => a.TransactionBookTablesId == Id);
        }

        public void Update(int Id, TransactionBookTables entity)
        {
            throw new NotImplementedException();
        }

        public List<TransactionBookTables> View()
        {
            return db.TransactionBookTables.Where(a => a.IsDelete ==false).ToList();
        }

        public List<TransactionBookTables> ViewClient()
        {
            throw new NotImplementedException();
        }
    }
}
