
/*
 * file: Dissonance.Auth/Data/ApplicationDbContext.cs
 * description: The database context for the application, used by OpenIddict and other services.
 * dependencies: Microsoft.EntityFrameworkCore
 * created: 2025-08-29
 */

using Microsoft.EntityFrameworkCore;

namespace Dissonance.Auth.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
