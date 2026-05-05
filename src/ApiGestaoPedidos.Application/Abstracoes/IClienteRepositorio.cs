using ApiGestaoPedidos.Domain.Clientes;

namespace ApiGestaoPedidos.Application.Abstracoes;

public interface IClienteRepositorio
{
    Task<Cliente?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<Cliente>> ListarAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);

    Task<int> ContarAsync(CancellationToken cancellationToken = default);

    Task<bool> ExisteClienteAtivoComEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<bool> ExisteClienteAtivoComDocumentoAsync(string documento, CancellationToken cancellationToken = default);

    Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken = default);
}