using System;

namespace Library.Domain.Entities
{
    public class Livro
    {
        public Guid Id { get; private set; }
        public string Titulo { get; private set; } = null!;
        public string Autor { get; private set; } = null!;
        public int AnoPublicacao { get; private set; }
        public bool Disponivel { get; private set; }

        protected Livro() { }

        public Livro(string titulo, string autor, int anoPublicacao, bool disponivel = true)
        {
            Id = Guid.NewGuid();
            Titulo = titulo;
            Autor = autor;
            AnoPublicacao = anoPublicacao;
            Disponivel = disponivel;
        }

        public void Update(string titulo, string autor, int anoPublicacao, bool disponivel)
        {
            Titulo = titulo;
            Autor = autor;
            AnoPublicacao = anoPublicacao;
            Disponivel = disponivel;
        }

        public void MarcarDisponivel() => Disponivel = true;
        public void MarcarIndisponivel() => Disponivel = false;
    }
}
