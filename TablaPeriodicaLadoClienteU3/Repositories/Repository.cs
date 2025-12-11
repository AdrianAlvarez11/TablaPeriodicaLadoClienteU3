using TablaPeriodicaLadoClienteU3.Models.Entities;

namespace TablaPeriodicaLadoClienteU3.Repositories
{
    public class Repository<T> where T : class
    {
        public Repository(TablaPeriodicaContext context)
        {
            Context = context;
        }

        public TablaPeriodicaContext Context { get; }

        public IEnumerable<T> GetAll()
        {
            return Context.Set<T>();
        }

        public T? Get(object id)
        {
            return Context.Find<T>(id);
        }

        public void Insert(T entity)
        {
            Context.Add(entity);
            Context.SaveChanges();
        }

        public void Update(T entity)
        {
            Context.Update(entity);
            Context.SaveChanges();

        }

        public void Delete(object id)
        {
            T? entity = Get(id);
            if (entity != null)
            {
                Context.Remove(entity);
                Context.SaveChanges();
            }

        }
    }
}
