using Parte_1_Entidades.Domain;

namespace Parte_1_Entidades.Repository
{
    public interface IClienteRepository
    {
        void Adicionar(Cliente cliente);
        Cliente? ObterPorId(Guid id);
        bool ExisteEmail(string email);
        void AtualizarNome(Cliente cliente);
        IEnumerable<Cliente> ObterTodos();
    }
}
