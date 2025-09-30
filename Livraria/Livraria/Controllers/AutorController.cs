using Livraria.DTOs;
using Livraria.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
            try
            {
                var autores = _autorService.BuscarAutoresPorNome(nomeAutor);

                if (autores == null)
                    return NotFound("Nenhum autor foi encontrado com esse nome.");

                return Ok(autores);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpPost("Adicionar")]
        public ActionResult<AutorDTO> Adicionar([FromBody] AddAutorDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Nome))
                return BadRequest("Informe o nome do autor.");

            try
            {
                var autor = _autorService.AdicionarAutor(dto);
                return Ok(autor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao adicionar autor: {ex.Message}");
            }
        }

            [HttpPut("Alterar")]
        public ActionResult<AutorDTO> TrocarNome(int id, [FromBody] string novoNome)
        {
            var autorAtualizado = _autorService.AtualizarNome(id, novoNome);

            if (autorAtualizado == null)
                return NotFound("Autor não encontrado.");

            return Ok(autorAtualizado);
        }

        [HttpDelete("Deletar/{id}")]
        public ActionResult<AutorDTO> DeletarAutor(int id)
        {
            try
            {
                var autorDeletado = _autorService.DeletarAutor(id);

                if (autorDeletado == null)
                    return NotFound("Autor não encontrado.");

                return Ok(autorDeletado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

    }
}


