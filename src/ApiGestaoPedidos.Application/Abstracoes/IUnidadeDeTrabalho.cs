namespace ApiGestaoPedidos.Application.Abstracoes;

public interface IUnidadeDeTrabalho
{
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
    Task<T> ExecutarEmTransacaoAsync<T>(Func<Task<T>> operacao, CancellationToken cancellationToken = default);
}