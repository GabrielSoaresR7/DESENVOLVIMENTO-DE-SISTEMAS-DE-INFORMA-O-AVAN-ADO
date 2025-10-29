using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Application.ViewModels;
using Library.Domain.Entities;
using Library.Domain.Interfaces;

namespace Library.Application.Services
{
    public class LivroService : ILivroService
    {
        private readonly ILivroRepository _repo;
        public LivroService(ILivroRepository repo)
        {
            _repo = repo;
        }

        public async Task<Guid> CreateAsync(LivroViewModel vm)
        {
            var l = new Livro(vm.Titulo, vm.Autor, vm.AnoPublicacao, vm.Disponivel);
            await _repo.AddAsync(l);
            return l.Id;
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repo.DeleteAsync(id);
        }

        public async Task<IEnumerable<LivroViewModel>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            var list = new List<LivroViewModel>();
            foreach (var i in items)
            {
                list.Add(new LivroViewModel
                {
                    Id = i.Id,
                    Titulo = i.Titulo,
                    Autor = i.Autor,
                    AnoPublicacao = i.AnoPublicacao,
                    Disponivel = i.Disponivel
                });
            }
            return list;
        }

        public async Task<LivroViewModel?> GetByIdAsync(Guid id)
        {
            var i = await _repo.GetByIdAsync(id);
            if (i == null) return null;
            return new LivroViewModel
            {
                Id = i.Id,
                Titulo = i.Titulo,
                Autor = i.Autor,
                AnoPublicacao = i.AnoPublicacao,
                Disponivel = i.Disponivel
            };
        }

        public async Task UpdateAsync(LivroViewModel vm)
        {
            var l = await _repo.GetByIdAsync(vm.Id);
            if (l == null) throw new Exception("Livro não encontrado");
            l.Update(vm.Titulo, vm.Autor, vm.AnoPublicacao, vm.Disponivel);
            await _repo.UpdateAsync(l);
        }
    }
}
