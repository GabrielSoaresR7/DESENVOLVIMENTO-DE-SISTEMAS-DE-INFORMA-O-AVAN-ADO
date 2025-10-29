using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Library.Application.Services;
using Library.Application.ViewModels;

namespace Library.Web.Controllers
{
    public class LivrosController : Controller
    {
        private readonly ILivroService _svc;
        public LivrosController(ILivroService svc)
        {
            _svc = svc;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _svc.GetAllAsync();
            return View(list);
        }

        public IActionResult Create()
        {
            return View(new LivroViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LivroViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            await _svc.CreateAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var vm = await _svc.GetByIdAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LivroViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            await _svc.UpdateAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var vm = await _svc.GetByIdAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var vm = await _svc.GetByIdAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _svc.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
