namespace ApiGestaoPedidos.Application.Pedidos;

public sealed record CriarItemPedidoRequest(
    Guid ProdutoId,
    int Quantidade);