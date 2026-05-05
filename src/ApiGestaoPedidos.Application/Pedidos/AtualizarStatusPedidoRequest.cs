using ApiGestaoPedidos.Domain.Pedidos;

namespace ApiGestaoPedidos.Application.Pedidos;

public sealed record AtualizarStatusPedidoRequest(
    StatusPedido Status,
    string? Motivo);