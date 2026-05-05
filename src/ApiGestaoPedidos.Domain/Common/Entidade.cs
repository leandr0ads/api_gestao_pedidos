namespace ApiGestaoPedidos.Domain.Comum;

public abstract class Entidade
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime DataCriacaoUtc { get; protected set; } = DateTime.UtcNow;
    public DateTime? DataAtualizacaoUtc { get; protected set; }

    protected void DefinirDataAtualizacao()
    {
        DataAtualizacaoUtc = DateTime.UtcNow;
    }
}