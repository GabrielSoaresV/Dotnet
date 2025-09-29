using System.Text.Json.Serialization;

namespace Livraria.Models
{
    public class Livro
    {
        public int LivroId { get; set; }
        public string? Titulo { get; set; }
        public ICollection<Autor> Autores { get; set; } = new List<Autor>();
    }
}
