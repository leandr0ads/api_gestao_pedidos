using ApiGestaoPedidos.Domain.Pedidos;

namespace ApiGestaoPedidos.Application.Pedidos;

public sealed record PedidoResponse(
    Guid Id,
    Guid ClienteId,
    StatusPedido Status,
    decimal ValorTotal,
    DateTime DataCriacaoUtc,
    DateTime? DataAtualizacaoUtc,
    IReadOnlyCollection<ItemPedidoResponse> Itens,
    IReadOnlyCollection<HistoricoStatusPedidoResponse> HistoricoStatus);