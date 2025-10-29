using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Library.Domain.Entities;
using Library.Domain.Interfaces;
using Library.Infrastructure.Data;

namespace Library.Infrastructure.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly LibraryContext _context;
        public LivroRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Livro livro)
        {
            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var l = await _context.Livros.FindAsync(id);
            if (l == null) return;
            _context.Livros.Remove(l);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Livro>> GetAllAsync()
        {
            return await _context.Livros.AsNoTracking().ToListAsync();
        }

        public async Task<Livro?> GetByIdAsync(Guid id)
        {
            return await _context.Livros.FindAsync(id);
        }

        public async Task UpdateAsync(Livro livro)
        {
            _context.Livros.Update(livro);
            await _context.SaveChangesAsync();
        }
    }
}
