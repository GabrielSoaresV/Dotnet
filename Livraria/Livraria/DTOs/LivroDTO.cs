namespace Livraria.DTOs
{
    public class LivroDTO
    {
        public int LivroId { get; set; }
        public string? Titulo { get; set; }

        // Lista de autores resumidos (para evitar loop infinito)
        public List<AutorResumoDTO> Autores { get; set; } = new();
    }

    // DTO resumido do Autor (usado dentro do LivroDTO)
    public class AutorResumoDTO
    {
        public int AutorId { get; set; }
        public string? Nome { get; set; }
    }
}
