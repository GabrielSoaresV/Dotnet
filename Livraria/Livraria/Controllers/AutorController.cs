using Livraria.Data;
using Livraria.DTOs;
using Livraria.Models;
using Livraria.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Livraria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutorController : ControllerBase
    {
        private readonly IAutorService _autorService;

        public AutorController(IAutorService autorService)
        {
            _autorService = autorService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<AutorDTO>> Get()
        {
            try
            {
                var autores = _autorService.GetAutores();

                if (autores == null || !autores.Any())
                    return NotFound("Nenhum autor encontrado.");

                return Ok(autores);
            }
            catch (Exception ex)
            {
                // Retorna 500 Internal Server Error com mensagem
                return StatusCode(500, $"Ocorreu um erro ao buscar autores: {ex.Message}");
            }
        }

        [HttpGet("Buscar")]
        public ActionResult<IEnumerable<AutorDTO>> GetBuscar([FromQuery] string nomeAutor)
        {
            if (string.IsNullOrEmpty(nomeAutor))
                return BadRequest("Informe o nome do Autor.");

            var autores = _autorService.GetAutores()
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

            if (!autores.Any())
                return NotFound("Nenhum autor foi encontrado com esse nome.");

            return Ok(autores);
            //}

            //[HttpPost("Adicionar")]
            //public ActionResult AdicionarAutor([FromBody] Autor autor)
            //{

            //    if (autor == null || string.IsNullOrEmpty(autor.Nome))
            //        return BadRequest("Preencha todos os campos!");

            //    _context.Autores.Add(autor);

            //    _context.SaveChanges();

            //    return Ok(autor);
            //}

            //[HttpPut("Alterar")]
            //public ActionResult TrocarNome(int id, [FromBody] string novoNome)
            //{
            //    var autor = _context.Autores.FirstOrDefault(a => a.AutorId == id);

            //    if (autor == null)
            //        return NotFound();

            //    autor.Nome = novoNome;
            //    _context.SaveChanges();

            //    return Ok(autor);
            //}

            //[HttpPut("Deletar/{id}")]
            //public ActionResult DeletarAutor(int id)
            //{
            //    var autor = _context.Autores.FirstOrDefault(a => a.AutorId == id);

            //    if (autor == null)
            //        return NotFound();

            //    _context.Autores.Remove(autor);

            //    _context.SaveChanges();

            //    return Ok(autor);
            //}
        }
    }
}
