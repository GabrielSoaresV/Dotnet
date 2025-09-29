using Livraria.Data;
using Livraria.DTOs;
using Livraria.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Livraria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivroController : ControllerBase
    {
        private readonly Context _context;
        public LivroController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<LivroDTO>> Get()
        {
            var livros = _context.Livros
                .Include(l => l.Autores) // carrega livros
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

            return Ok(livros);
        }

        [HttpGet("Buscar")]
        public ActionResult<IEnumerable<LivroDTO>> GetBuscar([FromQuery] string tituloLivro)
        {
            if (string.IsNullOrEmpty(tituloLivro))
                return BadRequest("Informe o nome do Livro.");

            var livros = _context.Livros
                .Include(l => l.Autores)
                .Where(l => l.Titulo.Contains(tituloLivro))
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

            if (!livros.Any())
                return NotFound("Nenhum autor foi encontrado com esse nome.");

            return Ok(livros);
        }

        [HttpPost("Adicionar")]
        public ActionResult AdicionarAutor([FromBody] Livro livros)
        {

            if (livros == null || string.IsNullOrEmpty(livros.Titulo))
                return BadRequest("Preencha todos os campos!");

            _context.Livros.Add(livros);

            _context.SaveChanges();

            return Ok(livros);
        }

        [HttpPut("Alterar")]
        public ActionResult TrocarTitulo(int id, [FromBody] string novoTitulo)
        {
            var livros = _context.Livros.FirstOrDefault(a => a.LivroId == id);

            if (livros == null)
                return NotFound();

            livros.Titulo = novoTitulo;
            _context.SaveChanges();

            return Ok(livros);
        }

        [HttpPut("Deletar")]
        public ActionResult DeletarLivro(int id, [FromBody] string DeletarLivro)
        {
            var livros = _context.Livros.FirstOrDefault(a => a.LivroId == id);

            if (livros == null)
                return NotFound();

            _context.Livros.Remove(livros);

            _context.SaveChanges();

            return Ok(livros);
        }
    }
}
