using ApiGestaoPedidos.Application.Abstracoes;
using ApiGestaoPedidos.Domain.Pedidos;
using ApiGestaoPedidos.Infrastructure.Dados;
using Microsoft.EntityFrameworkCore;

namespace ApiGestaoPedidos.Infrastructure.Repositorios;

public class PedidoRepositorio : IPedidoRepositorio
{
    private readonly AplicacaoDbContext _context;

    public PedidoRepositorio(AplicacaoDbContext context)
    {
        _context = context;
    }

    public Task<Pedido?> ObterPorIdAsync(
    Guid id,
    CancellationToken cancellationToken = default)
    {
        return _context.Pedidos
            .Include(pedido => pedido.Itens)
            .Include(pedido => pedido.HistoricoStatus)
            .FirstOrDefaultAsync(pedido => pedido.Id == id, cancellationToken);
    }

    public Task<List<Pedido>> ListarAsync(
    int pagina,
    int tamanhoPagina,
    CancellationToken cancellationToken = default)
    {
        return _context.Pedidos
            .Include(pedido => pedido.Itens)
            .Include(pedido => pedido.HistoricoStatus)
            .OrderByDescending(pedido => pedido.DataCriacaoUtc)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);
    }

    public Task<int> ContarAsync(CancellationToken cancellationToken = default)
    {
        return _context.Pedidos
            .CountAsync(cancellationToken);
    }

    public async Task AdicionarAsync(
        Pedido pedido,
        CancellationToken cancellationToken = default)
    {
        await _context.Pedidos.AddAsync(pedido, cancellationToken);
    }
}