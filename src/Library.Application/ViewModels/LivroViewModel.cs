using System;
using System.ComponentModel.DataAnnotations;

namespace Library.Application.ViewModels
{
    public class LivroViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Titulo { get; set; } = null!;

        [Required]
        [StringLength(150)]
        public string Autor { get; set; } = null!;

        [Range(0, 3000)]
        [Display(Name = "Ano de Publicação")]
        public int AnoPublicacao { get; set; }

        [Display(Name = "Disponível")]
        public bool Disponivel { get; set; } = true;
    }
}
