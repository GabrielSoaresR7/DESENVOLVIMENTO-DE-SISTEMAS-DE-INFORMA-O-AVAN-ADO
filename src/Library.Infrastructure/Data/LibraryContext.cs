using Microsoft.EntityFrameworkCore;
using Library.Domain.Entities;

namespace Library.Infrastructure.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Livro> Livros { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Livro>(b =>
            {
                b.HasKey(e => e.Id);
                b.Property(e => e.Titulo).HasMaxLength(200).IsRequired();
                b.Property(e => e.Autor).HasMaxLength(150).IsRequired();
                b.Property(e => e.AnoPublicacao).IsRequired();
                b.Property(e => e.Disponivel).IsRequired();
            });
        }
    }
}
