namespace Parte_1_Entidades.Commands
{
    public class CriarClienteCommand
    {
        public required string Nome { get; set; }
        public required string Email { get; set; }
        public DateTime DataNascimento { get; set; }
    }
}
