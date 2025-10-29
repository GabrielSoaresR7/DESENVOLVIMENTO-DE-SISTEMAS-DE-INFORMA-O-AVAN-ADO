using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Library.Infrastructure.Factory
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<Data.LibraryContext>
    {
        public Data.LibraryContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<Data.LibraryContext>();
            builder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=LibraryDb;Trusted_Connection=True;MultipleActiveResultSets=true");
            return new Data.LibraryContext(builder.Options);
        }
    }
}
