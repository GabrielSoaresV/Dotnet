using Parte_1_Entidades.Data;
using Parte_1_Entidades.Domain;

namespace Parte_1_Entidades.Repository
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Adicionar(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
        }

        public Cliente? ObterPorId(Guid id)
        {
            return _context.Clientes.FirstOrDefault(c => c.Id == id);
        }

        public bool ExisteEmail(string email)
        {
            return _context.Clientes.Any(c => c.Email == email);
        }

        public void AtualizarNome(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            _context.SaveChanges();
        }

        public IEnumerable<Cliente> ObterTodos()
        {
            return _context.Clientes.ToList();
        }
    }
}
