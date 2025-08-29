/*
 * file: Dissonance.Auth/Repositories/Implementations/UnitOfWork.cs
 * description: An implementation of the Unit of Work pattern.
 * dependencies: Dissonance.Auth.Data, Dissonance.Auth.Repositories.Interfaces
 * created: 2025-08-29
 */

using Dissonance.Auth.Data;
using Dissonance.Auth.Repositories.Interfaces;

namespace Dissonance.Auth.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        // Add repository properties here
        // e.g. public IUserRepository Users { get; private set; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            // Initialize repositories here
            // e.g. Users = new UserRepository(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
