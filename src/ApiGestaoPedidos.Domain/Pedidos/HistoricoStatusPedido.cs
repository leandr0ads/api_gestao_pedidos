using ApiGestaoPedidos.Domain.Comum;

namespace ApiGestaoPedidos.Domain.Pedidos;

public class HistoricoStatusPedido : Entidade
{
    public Guid PedidoId { get; private set; }
    public StatusPedido? StatusAnterior { get; private set; }
    public StatusPedido NovoStatus { get; private set; }
    public DateTime DataAlteracaoUtc { get; private set; }
    public string? Motivo { get; private set; }

    private HistoricoStatusPedido()
    {
    }

    public HistoricoStatusPedido(
        Guid pedidoId,
        StatusPedido? statusAnterior,
        StatusPedido novoStatus,
        string? motivo)
    {
        if (pedidoId == Guid.Empty)
            throw new ArgumentException("O pedido é obrigatório.", nameof(pedidoId));

        PedidoId = pedidoId;
        StatusAnterior = statusAnterior;
        NovoStatus = novoStatus;
        Motivo = motivo?.Trim();
        DataAlteracaoUtc = DateTime.UtcNow;
    }
}