namespace Parte_1_Entidades.Commands
{
    public class AtualizarNomeClienteCommand
    {
        public Guid ClienteId { get; set; }
        public required string NovoNome { get; set; }
    }
}
