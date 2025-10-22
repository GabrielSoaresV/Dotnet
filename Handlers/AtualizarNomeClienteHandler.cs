using Parte_1_Entidades.Commands;
using Parte_1_Entidades.Repository;

namespace Parte_1_Entidades.Handlers
{
    public class AtualizarNomeClienteHandler
    {
        private readonly IClienteRepository _repository;

        public AtualizarNomeClienteHandler(IClienteRepository repository)
        {
            _repository = repository;
        }

        public void Handle(AtualizarNomeClienteCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            if (string.IsNullOrWhiteSpace(command.NovoNome))
                throw new ArgumentException("O novo nome não pode ser vazio.");

            var cliente = _repository.ObterPorId(command.ClienteId);
            if (cliente == null)
                throw new Exception("Cliente não encontrado.");

            cliente.AtualizarNome(command.NovoNome);
            _repository.AtualizarNome(cliente);
        }

    }
}
