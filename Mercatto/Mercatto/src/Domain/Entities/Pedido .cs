using Mercatto.src.Domain.Exceptions;

namespace Mercatto.src.Domain.Entities
{

    public enum StatusPedido
    {
        Novo,
        Pago,
        Enviado,
        Cancelado
    }

    public class Pedido
    {
        public Guid Id { get; private set; }
        public Guid ClienteId { get; private set; }
        public DateTime Data { get; private set; }
        public StatusPedido Status { get; private set; }

        public Pedido(Guid clienteId)
        {
            if (clienteId == Guid.Empty)
                throw new DomainException("O cliente é obrigatório.");

            Id = Guid.NewGuid();
            ClienteId = clienteId;
            Data = DateTime.UtcNow;
            Status = StatusPedido.Novo;
        }

        public void AlterarStatus(StatusPedido novoStatus)
        {
            if (!TransicaoValida(Status, novoStatus))
                throw new DomainException($"Transição inválida de '{Status}' para '{novoStatus}'.");

            Status = novoStatus;
        }

        private bool TransicaoValida(StatusPedido statusAtual, StatusPedido novoStatus)
        {
            return statusAtual switch
            {
                StatusPedido.Novo => novoStatus == StatusPedido.Pago || novoStatus == StatusPedido.Cancelado,
                StatusPedido.Pago => novoStatus == StatusPedido.Enviado || novoStatus == StatusPedido.Cancelado,
                StatusPedido.Enviado => false,
                StatusPedido.Cancelado => false,
                _ => false
            };
        }
    }
}