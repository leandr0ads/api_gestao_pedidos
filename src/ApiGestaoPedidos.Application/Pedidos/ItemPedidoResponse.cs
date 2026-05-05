namespace ApiGestaoPedidos.Application.Pedidos;

public sealed record ItemPedidoResponse(
    Guid Id,
    Guid ProdutoId,
    int Quantidade,
    decimal PrecoUnitario,
    decimal ValorTotal);