using System;
using Microsoft.EntityFrameworkCore;
using ReadMoreBooks.Models;


namespace ConsoleApp1
{
    public class BooksDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
           @"Server=localhost,1433;Database=ReadMoreBooks;User Id=SA;Password=SQLConnect1!;TrustServerCertificate=True;"
            , sqlOptions =>
            { sqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null); });

        }



        // protected override void OnModelCreating(ModelBuilder modelBuilder)
        // {
        //     modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        //     base.OnModelCreating(modelBuilder);

        // }

    }
    public class eventHubDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
           @"Server=localhost,1433;Database=EventHub;User Id=SA;Password=SQLConnect1!;TrustServerCertificate=True;"
            , sqlOptions =>
            { sqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null); });

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(eventHubDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

    }
}
