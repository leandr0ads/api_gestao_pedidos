using ApiGestaoPedidos.Domain.Produtos;

namespace ApiGestaoPedidos.Application.Abstracoes;

public interface IProdutoRepositorio
{
    Task<Produto?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Produto>> ListarAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);

    Task<int> ContarAsync(CancellationToken cancellationToken = default); Task<List<Produto>> ObterPorIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Produto produto, CancellationToken cancellationToken = default);
}