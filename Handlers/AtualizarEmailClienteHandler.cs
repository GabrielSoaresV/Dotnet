using Parte_1_Entidades.Commands;
using Parte_1_Entidades.Repository;

namespace Parte_1_Entidades.Handlers
{
    public class AtualizarEmailClienteHandler
    {
        private readonly IClienteRepository _repository;

        public AtualizarEmailClienteHandler(IClienteRepository repository)
        {
            _repository = repository;
        }

        public void Handle(AtualizarEmailClienteCommand command)
        {
            var cliente = _repository.ObterPorId(command.ClienteId);
            if (cliente == null)
                throw new Exception("Cliente não encontrado.");

            cliente.AtualizarEmail(command.NovoEmail);

            _repository.AtualizarNome(cliente);
        }
    }
}
