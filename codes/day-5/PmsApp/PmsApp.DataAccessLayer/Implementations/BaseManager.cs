using PmsApp.CoreInfastructure.Abstractions;
using PmsApp.Repository.Context;

namespace PmsApp.DataAccessLayer.Implementations
{
    public class BaseManager<T, TId>(HitachiDbContext context) : IDataAccessManager<T, TId>
    {
        private readonly HitachiDbContext context = context;
        public T Add(T data)
        {
            var tracker = context.Add(data);
            var res = context.SaveChanges();
            return res > 0 ? (T)tracker.Entity : throw new Exception();
        }

        public T Delete(TId id)
        {
            throw new NotImplementedException();
        }

        public T? Get(TId id)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyCollection<T> GetAll()
        {
            throw new NotImplementedException();
        }

        public T Update(TId id, T data)
        {
            throw new NotImplementedException();
        }
    }
}
