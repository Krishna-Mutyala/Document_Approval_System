
using Microsoft.EntityFrameworkCore;
using DocFlow.Domain;

namespace DocFlow.Infrastructure.EF
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Document> Documents => Set<Document>();
        public DbSet<DocumentVersion> DocumentVersions => Set<DocumentVersion>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
