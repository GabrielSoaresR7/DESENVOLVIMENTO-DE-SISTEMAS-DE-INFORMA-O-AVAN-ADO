using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Domain.Entities;

namespace Library.Domain.Interfaces
{
    public interface ILivroRepository
    {
        Task<Livro?> GetByIdAsync(Guid id);
        Task<IEnumerable<Livro>> GetAllAsync();
        Task AddAsync(Livro livro);
        Task UpdateAsync(Livro livro);
        Task DeleteAsync(Guid id);
    }
}
