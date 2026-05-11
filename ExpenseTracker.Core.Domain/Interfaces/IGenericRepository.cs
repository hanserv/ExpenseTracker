namespace ToDoList.Core.Domain.Interfaces
{
    public interface IGenericRepository<Entity> where Entity : class
    {
        Task<Entity> AddAsync(Entity entity);
        Task<IEnumerable<Entity>> GetAllAsync();
        IQueryable<Entity> GetAllQuery();
        Task<Entity?> GetByIdAsync(int Id);
        Task DeleteAsync(int id);
        Task UpdateAsync(Entity entity);
    }
}