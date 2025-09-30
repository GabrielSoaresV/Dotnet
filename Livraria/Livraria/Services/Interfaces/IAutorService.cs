using Livraria.DTOs;
using Livraria.Models;

namespace Livraria.Services.Interfaces
{
    public interface IAutorService
    {
        object AdicionarAutor(AddAutorDTO dto);
        object AtualizarNome(int id, string novoNome);
        object BuscarAutoresPorNome(string nomeAutor);
        object DeletarAutor(int id);
        IEnumerable<AutorDTO> GetAutores();
    }
}
