using Parte_1_Entidades.Commands;
using Parte_1_Entidades.Domain;
using Parte_1_Entidades.Repository;

namespace Parte_1_Entidades.Handlers
{
    public class CriarClienteHandler
    {
        private readonly IClienteRepository _repository;

        public CriarClienteHandler(IClienteRepository repository)
        {
            _repository = repository;
        }

        public void Handle(CriarClienteCommand command)
        {
            if (_repository.ExisteEmail(command.Email))
                throw new Exception("Email já cadastrado.");

            var cliente = new Cliente(Guid.NewGuid(), command.Nome, command.Email, command.DataNascimento);
            _repository.Adicionar(cliente);
        }
    }
}
