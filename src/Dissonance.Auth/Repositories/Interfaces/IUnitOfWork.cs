/*
 * file: Dissonance.Auth/Repositories/Interfaces/IUnitOfWork.cs
 * description: An interface for the Unit of Work pattern.
 * dependencies:
 * created: 2025-08-29
 */

namespace Dissonance.Auth.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Add repository interfaces here
        // e.g. IUserRepository Users { get; }

        Task<int> CompleteAsync();
    }
}
