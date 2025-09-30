using Livraria.Data;
using Livraria.DTOs;
using Livraria.Models;
using Livraria.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Livraria.Services.Services
{
    public class AutorService : IAutorService
    {
        private readonly Context _context;
        public AutorService(Context context) { _context = context; }
        public IEnumerable<AutorDTO> GetAutores()
        {
            try
            {
                var autores = _context.Autores
                    .Include(a => a.Livros)
                    .Select(a => new AutorDTO
                    {
                        AutorId = a.AutorId,
                        Nome = a.Nome,
                        Livros = a.Livros
                            .Select(l => new LivroResumoDTO
                            {
                                LivroId = l.LivroId,
                                Titulo = l.Titulo
                            }).ToList()
                    })
                    .ToList();

                return autores;
            }
            catch
            {
                throw;
            }
        }

        public IEnumerable<AutorDTO> BuscarAutoresPorNome(string nomeAutor)
        {
            if (string.IsNullOrEmpty(nomeAutor))
                throw new ArgumentException("Informe o nome do Autor.");

            try
            {
                var autores = _context.Autores
                    .Include(a => a.Livros)
                    .Where(a => a.Nome.Contains(nomeAutor))
                    .Select(a => new AutorDTO
                    {
                        AutorId = a.AutorId,
                        Nome = a.Nome,
                        Livros = a.Livros
                            .Select(l => new LivroResumoDTO
                            {
                                LivroId = l.LivroId,
                                Titulo = l.Titulo
                            }).ToList()
                    })
                    .ToList();

                return autores;
            }
            catch
            {
                throw;
            }
        }

        object IAutorService.BuscarAutoresPorNome(string nomeAutor)
        {
            return BuscarAutoresPorNome(nomeAutor);
        }

        public object AdicionarAutor(Autor autor)
        {
            throw new NotImplementedException();
        }

        public AutorDTO AtualizarNome(int id, string novoNome)
        {
            var autor = _context.Autores
                .Include(a => a.Livros)
                .FirstOrDefault(a => a.AutorId == id);

            if (autor == null)
                return null;

            autor.Nome = novoNome;
            _context.SaveChanges();

            return new AutorDTO
            {
                AutorId = autor.AutorId,
                Nome = autor.Nome,
                Livros = autor.Livros.Select(l => new LivroResumoDTO
                {
                    LivroId = l.LivroId,
                    Titulo = l.Titulo
                }).ToList()
            };
        }

        object IAutorService.AtualizarNome(int id, string novoNome)
        {
            return AtualizarNome(id, novoNome);
        }

        public AutorDTO DeletarAutor(int id)
        {
            var autor = _context.Autores
                .Include(a => a.Livros)
                .FirstOrDefault(a => a.AutorId == id);

            if (autor == null)
                return null;

            _context.Autores.Remove(autor);
            _context.SaveChanges();

            return new AutorDTO
            {
                AutorId = autor.AutorId,
                Nome = autor.Nome,
                Livros = autor.Livros.Select(l => new LivroResumoDTO
                {
                    LivroId = l.LivroId,
                    Titulo = l.Titulo
                }).ToList()
            };
        }

        object IAutorService.DeletarAutor(int id)
        {
            return DeletarAutor(id);
        }

        public AutorDTO AdicionarAutor(AddAutorDTO dto)
        {
            var autor = new Autor { Nome = dto.Nome };
            _context.Autores.Add(autor);
            _context.SaveChanges();

            return new AutorDTO
            {
                AutorId = autor.AutorId,
                Nome = autor.Nome,
                Livros = new List<LivroResumoDTO>()
            };
        }

        object IAutorService.AdicionarAutor(AddAutorDTO dto)
        {
            return AdicionarAutor(dto);
        }
    }
}
