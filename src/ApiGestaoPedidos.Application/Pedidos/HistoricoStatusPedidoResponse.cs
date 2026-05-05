using ApiGestaoPedidos.Domain.Pedidos;

namespace ApiGestaoPedidos.Application.Pedidos;

public sealed record HistoricoStatusPedidoResponse(
    Guid Id,
    StatusPedido? StatusAnterior,
    StatusPedido NovoStatus,
    DateTime DataAlteracaoUtc,
    string? Motivo);