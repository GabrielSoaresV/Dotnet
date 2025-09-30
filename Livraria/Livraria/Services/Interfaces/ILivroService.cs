using Livraria.DTOs;
using Livraria.Models;

namespace Livraria.Services.Interfaces
{
    public interface ILivroService
    {
        object AdicionarLivro(AddLivroDTO dto);
        object AtualizarTitulo(int id, string novoTitulo);
        object BuscarLivrosPorTitulo(string tituloLivro);
        object DeletarLivro(int id);
        IEnumerable<LivroDTO> GetLivros();
    }
}
