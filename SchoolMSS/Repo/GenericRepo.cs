using Microsoft.EntityFrameworkCore;
using SchoolMSS.Models.Data;
using SchoolMSS.Repo.IRepo;

namespace SchoolMSS.Repo
{
    public class GenericRepo<TEntity> : IGenericRepo<TEntity> where TEntity : class
    {
        protected readonly AppDbContext _context;
        readonly DbSet<TEntity> set;

        public GenericRepo(AppDbContext context)
        {
            _context = context;
            set = _context.Set<TEntity>();
        }

        public async Task Create(TEntity entity)
        {
             await set.AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
           set.Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAll()
        {
            var entities = await set.ToListAsync();
            return entities;
        }

        public async Task<TEntity> GetById(int id)
        {
           var e = await set.FindAsync(id);
            return e;
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(TEntity entity)
        {
            set.Update(entity);
        }
    }
}
