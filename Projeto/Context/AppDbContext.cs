using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Projeto.Entities;
using Projeto.Models;

namespace Projeto.Context
{
    //DbContext
    //
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) {}

        // public DbSet<User> Users { get; set; }


        public DbSet<Category> Categories { get; set; }
        public DbSet<Active> Actives { get; set; }
        public DbSet<SearchActive> SearchActives { get; set; }







        /* Aplicação de Update na data de criação do ativo e atualização do mesmo */
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<Active>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.DateCreated = DateTime.UtcNow;
                    entry.Entity.LastUpdate = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.LastUpdate = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Active>()
                .Property(b => b.DateCreated)
                .HasDefaultValueSql("getutcdate()");

            modelBuilder.Entity<Active>()
                .Property(b => b.LastUpdate)
                .HasDefaultValueSql("getutcdate()");
        }
    
    }
}
