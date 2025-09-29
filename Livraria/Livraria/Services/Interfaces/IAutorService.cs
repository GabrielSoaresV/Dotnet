using Livraria.DTOs;
using Livraria.Models;

namespace Livraria.Services.Interfaces
{
    public interface IAutorService
    {
        IEnumerable<AutorDTO> GetAutores();
    }
}
