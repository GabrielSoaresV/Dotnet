using Livraria.Data;
using Livraria.DTOs;
using Livraria.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Livraria.Services.Services
{
    public class LivroService : ILivroService
    {
        private readonly Context _context;
        public LivroService(Context context) {  _context = context; }

        public IEnumerable<LivroDTO> Livros
        {
            get
            {
                try
                {
                    var livros = _context.Livros
                        .Include(l => l.Autores)
                        .Select(l => new LivroDTO
                        {
                            LivroId = l.LivroId,
                            Titulo = l.Titulo,
                            Autores = l.Autores
                                .Select(a => new AutorResumoDTO
                                {
                                    AutorId = a.AutorId,
                                    Nome = a.Nome
                                }).ToList()
                        })
                        .ToList();

                    return livros;
                }
                catch
                {
                    throw;
                }
            }
        }

        public object AdicionarLivro(AddLivroDTO dto)
        {
            throw new NotImplementedException();
        }

        public object AtualizarTitulo(int id, string novoTitulo)
        {
            throw new NotImplementedException();
        }

        public object BuscarLivroPorTitulo(string TituloLivro)
        {
            throw new NotImplementedException();
        }

        public object BuscarLivrosPorTitulo(string tituloLivro)
        {
            throw new NotImplementedException();
        }

        public object DeletarLivro(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<LivroDTO> GetLivros()
        {
            try
            {
                var livros = _context.Livros
                    .Include(l => l.Autores) 
                    .Select(l => new LivroDTO
                    {
                        LivroId = l.LivroId,
                        Titulo = l.Titulo,
                        Autores = l.Autores
                            .Select(a => new AutorResumoDTO
                            {
                                AutorId = a.AutorId,
                                Nome = a.Nome
                            }).ToList()
                    })
                    .ToList();

                return livros;
            }
            catch
            {
                throw;
            }
        }
    }
}

