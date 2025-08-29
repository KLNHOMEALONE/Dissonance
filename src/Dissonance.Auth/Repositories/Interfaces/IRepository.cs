/*
 * file: Dissonance.Auth/Repositories/Interfaces/IRepository.cs
 * description: A generic repository interface with basic CRUD operations.
 * dependencies:
 * created: 2025-08-29
 */

using System.Linq.Expressions;

namespace Dissonance.Auth.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> expression);
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
    }
}
