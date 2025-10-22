namespace Parte_1_Entidades.Commands
{
    public class AtualizarEmailClienteCommand
    {
        public Guid ClienteId { get; set; }
        public required string NovoEmail { get; set; } = null!;
    }
}
