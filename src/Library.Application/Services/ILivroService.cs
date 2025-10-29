using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Application.ViewModels;

namespace Library.Application.Services
{
    public interface ILivroService
    {
        Task<IEnumerable<LivroViewModel>> GetAllAsync();
        Task<LivroViewModel?> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(LivroViewModel vm);
        Task UpdateAsync(LivroViewModel vm);
        Task DeleteAsync(Guid id);
    }
}
