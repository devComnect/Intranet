using Microsoft.EntityFrameworkCore;
using Projeto.Entities;

namespace Projeto.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):
            base(options)
        {}

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    UserName = "Rengoku",
                    Email = "Rengoku@hotmail.com",
                    Password = "test321",
                     
                });
        }
    }
}
