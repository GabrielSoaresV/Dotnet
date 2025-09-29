using Livraria.Data;
using Livraria.DTOs;
using Livraria.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Livraria.Services.Services
{
    public class AutorService : IAutorService
    {
        private readonly Context _context;
        public AutorService(Context context)
        {
            _context = context;
        }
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
    }
}
