using ApiGestaoPedidos.Domain.Pedidos;

namespace ApiGestaoPedidos.Application.Abstracoes;

public interface IPedidoRepositorio
{
    Task<Pedido?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Pedido>> ListarAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
    Task<int> ContarAsync(CancellationToken cancellationToken = default);
    Task AdicionarAsync(Pedido pedido, CancellationToken cancellationToken = default);
}