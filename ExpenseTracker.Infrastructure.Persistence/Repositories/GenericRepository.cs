using ExpenseTracker.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using ToDoList.Core.Domain.Interfaces;

namespace ExpenseTracker.Infrastructure.Persistence.Repositories
{
    public class GenericRepository<Entity> : IGenericRepository<Entity> where Entity : class
    {
        protected readonly ExpenseTrackerContext _context;
        private readonly DbSet<Entity> _dbSet;
        public GenericRepository(ExpenseTrackerContext context)
        {
            _context = context;
            _dbSet = _context.Set<Entity>();
        }

        public virtual async Task<Entity> AddAsync(Entity entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);

            _dbSet.Remove(entity!);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<IEnumerable<Entity>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual IQueryable<Entity> GetAllQuery()
        {
            return _dbSet.AsQueryable();
        }

        public virtual async Task<Entity?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task UpdateAsync(Entity entity)
        {
            _dbSet.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
