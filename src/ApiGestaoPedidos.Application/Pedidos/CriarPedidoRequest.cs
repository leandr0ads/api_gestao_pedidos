namespace ApiGestaoPedidos.Application.Pedidos;

public sealed record CriarPedidoRequest(
    Guid ClienteId,
    List<CriarItemPedidoRequest> Itens);