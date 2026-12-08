using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TARge25shop.Core.Domain;

namespace TARge25shop.Data
{
    public class TARge25ShopContext : IdentityDbContext<ApplicationUser>
    {
        public TARge25ShopContext(DbContextOptions<TARge25ShopContext> options)
            : base(options)
        {
        }

        public DbSet<Spaceship> Spaceships { get; set; }
        public DbSet<Kindergarten> Kindergarten { get; set; }
        public DbSet<FileToApi> FileToApis { get; set; }
        public DbSet<Realestate> Realestate { get; set; }
        public DbSet<FileToDatabase> FileToDatabases { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Loan> Loans { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<Loan>()
                    .HasOne(x => x.Book)
                    .WithMany(x => x.Loans)
                    .HasForeignKey(x => x.BookId)
                    .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Loan>()
                    .HasOne(x => x.Reader)
                    .WithMany(x => x.Loans)
                    .HasForeignKey(x => x.ReaderId)
                    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
