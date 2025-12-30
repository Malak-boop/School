using Microsoft.EntityFrameworkCore;
using Schoo.DataBase;
using Schoo.Repository.Irepo;

namespace Schoo.Repository.repo
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private readonly AppDbContext _context;

        public GenericRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task Create(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public async Task Delete(int id)
        {
            var find=await _context.Set<T>().FindAsync(id);
              _context.Set<T>().Remove(find);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            var find = await _context.Set<T>().FindAsync(id);
            return find;
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public async Task Update(T entity)
        {
              _context.Set<T>().Update(entity);

        }
    }
}
