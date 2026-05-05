using ApiGestaoPedidos.Application.Abstracoes;
using ApiGestaoPedidos.Domain.Clientes;
using ApiGestaoPedidos.Infrastructure.Dados;
using Microsoft.EntityFrameworkCore;

namespace ApiGestaoPedidos.Infrastructure.Repositorios;

public class ClienteRepositorio : IClienteRepositorio
{
    private readonly AplicacaoDbContext _context;

    public ClienteRepositorio(AplicacaoDbContext context)
    {
        _context = context;
    }

    public Task<Cliente?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _context.Clientes
            .FirstOrDefaultAsync(cliente => cliente.Id == id, cancellationToken);
    }

    public Task<List<Cliente>> ListarAsync(
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default)
    {
        return _context.Clientes
            .OrderBy(cliente => cliente.Nome)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);
    }

    public Task<int> ContarAsync(CancellationToken cancellationToken = default)
    {
        return _context.Clientes
            .CountAsync(cancellationToken);
    }

    public Task<bool> ExisteClienteAtivoComEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return _context.Clientes
            .AnyAsync(cliente => cliente.Email == email && cliente.Ativo, cancellationToken);
    }

    public Task<bool> ExisteClienteAtivoComDocumentoAsync(
        string documento,
        CancellationToken cancellationToken = default)
    {
        return _context.Clientes
            .AnyAsync(cliente => cliente.Documento == documento && cliente.Ativo, cancellationToken);
    }

    public async Task AdicionarAsync(
        Cliente cliente,
        CancellationToken cancellationToken = default)
    {
        await _context.Clientes.AddAsync(cliente, cancellationToken);
    }
}