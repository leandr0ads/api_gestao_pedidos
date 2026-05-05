using ApiGestaoPedidos.Application.Abstracoes;
using Microsoft.EntityFrameworkCore;

namespace ApiGestaoPedidos.Infrastructure.Dados;

public class UnidadeDeTrabalho : IUnidadeDeTrabalho
{
    private readonly AplicacaoDbContext _context;

    public UnidadeDeTrabalho(AplicacaoDbContext context)
    {
        _context = context;
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<T> ExecutarEmTransacaoAsync<T>(
        Func<Task<T>> operacao,
        CancellationToken cancellationToken = default)
    {
        await using var transacao = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var resultado = await operacao();

            await _context.SaveChangesAsync(cancellationToken);
            await transacao.CommitAsync(cancellationToken);

            return resultado;
        }
        catch
        {
            await transacao.RollbackAsync(cancellationToken);
            throw;
        }
    }
}