using Microsoft.AspNetCore.Mvc;
using Parte_1_Entidades.Commands;
using Parte_1_Entidades.Handlers;
using Parte_1_Entidades.Repository;

namespace Parte_1_Entidades.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly CriarClienteHandler _criarHandler;
        private readonly AtualizarNomeClienteHandler _atualizarHandler;
        private readonly AtualizarEmailClienteHandler _atualizarEmailHandler;
        private readonly IClienteRepository _repository;

        public ClientesController(
            CriarClienteHandler criarHandler,
            AtualizarNomeClienteHandler atualizarHandler,
            AtualizarEmailClienteHandler atualizarEmailHandler,
            IClienteRepository repository)
        {
            _criarHandler = criarHandler ?? throw new ArgumentNullException(nameof(criarHandler));
            _atualizarHandler = atualizarHandler ?? throw new ArgumentNullException(nameof(atualizarHandler));
            _atualizarEmailHandler = atualizarEmailHandler ?? throw new ArgumentNullException(nameof(atualizarEmailHandler));
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        [HttpPost]
        public IActionResult Criar([FromBody] CriarClienteCommand command)
        {
            _criarHandler.Handle(command);
            return Ok("Cliente criado com sucesso!");
        }

        [HttpGet]
        public IActionResult Listar()
        {
            var clientes = _repository.ObterTodos();
            return Ok(clientes);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(Guid id, [FromBody] AtualizarNomeClienteCommand command)
        {
            try
            {
                command.ClienteId = id;
                _atualizarHandler.Handle(command);
                return Ok("Nome atualizado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocorreu um erro: {ex.Message}");
            }
        }

        [HttpPut("{id}/email")]
        public IActionResult AtualizarEmail(Guid id, [FromBody] AtualizarEmailClienteCommand command)
        {
            if (id != command.ClienteId)
                return BadRequest("Id do cliente não encontrado.");

            _atualizarEmailHandler.Handle(command);
            return NoContent();
        }
    }
}
