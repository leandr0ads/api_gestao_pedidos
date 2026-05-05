using ApiGestaoPedidos.Application.Abstracoes;
using ApiGestaoPedidos.Domain.Produtos;
using ApiGestaoPedidos.Infrastructure.Dados;
using Microsoft.EntityFrameworkCore;

namespace ApiGestaoPedidos.Infrastructure.Repositorios;

public class ProdutoRepositorio : IProdutoRepositorio
{
    private readonly AplicacaoDbContext _context;

    public ProdutoRepositorio(AplicacaoDbContext context)
    {
        _context = context;
    }

    public Task<Produto?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _context.Produtos
            .FirstOrDefaultAsync(produto => produto.Id == id, cancellationToken);
    }

    public Task<List<Produto>> ListarAsync(
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default)
    {
        return _context.Produtos
            .OrderBy(produto => produto.Nome)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);
    }

    public Task<int> ContarAsync(CancellationToken cancellationToken = default)
    {
        return _context.Produtos
            .CountAsync(cancellationToken);
    }

    public Task<List<Produto>> ObterPorIdsAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        return _context.Produtos
            .Where(produto => ids.Contains(produto.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task AdicionarAsync(
        Produto produto,
        CancellationToken cancellationToken = default)
    {
        await _context.Produtos.AddAsync(produto, cancellationToken);
    }
}