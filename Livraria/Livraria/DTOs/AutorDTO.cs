namespace Livraria.DTOs
{
    public class AutorDTO
    {
        public int AutorId { get; set; }
        public string? Nome { get; set; }

        // Lista de livros resumidos (para evitar loop infinito)
        public List<LivroResumoDTO> Livros { get; set; } = new();
    }

    // DTO resumido do Livro (usado dentro do AutorDTO)
    public class LivroResumoDTO
    {
        public int LivroId { get; set; }
        public string? Titulo { get; set; }
    }
}
