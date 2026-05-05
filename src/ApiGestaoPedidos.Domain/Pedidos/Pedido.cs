using ApiGestaoPedidos.Domain.Comum;

namespace ApiGestaoPedidos.Domain.Pedidos;

public class Pedido : Entidade
{
    private readonly List<ItemPedido> _itens = [];
    private readonly List<HistoricoStatusPedido> _historicoStatus = [];

    public Guid ClienteId { get; private set; }
    public StatusPedido Status { get; private set; }
    public decimal ValorTotal { get; private set; }

    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();
    public IReadOnlyCollection<HistoricoStatusPedido> HistoricoStatus => _historicoStatus.AsReadOnly();

    private Pedido()
    {
    }

    public Pedido(Guid clienteId, IEnumerable<ItemPedido> itens)
    {
        if (clienteId == Guid.Empty)
            throw new ArgumentException("O cliente é obrigatório.", nameof(clienteId));

        if (itens is null || !itens.Any())
            throw new ArgumentException("O pedido deve possuir ao menos um item.", nameof(itens));

        ClienteId = clienteId;
        Status = StatusPedido.Criado;

        foreach (var item in itens)
        {
            item.DefinirPedidoId(Id);
            _itens.Add(item);
        }

        ValorTotal = _itens.Sum(item => item.ValorTotal);

        AdicionarHistoricoStatus(null, StatusPedido.Criado, "Pedido criado.");
    }

    public void MarcarComoPago(string? motivo = null)
    {
        AlterarStatus(StatusPedido.Pago, motivo);
    }

    public void MarcarComoEnviado(string? motivo = null)
    {
        AlterarStatus(StatusPedido.Enviado, motivo);
    }

    public void Cancelar(string? motivo = null)
    {
        AlterarStatus(StatusPedido.Cancelado, motivo);
    }

    private void AlterarStatus(StatusPedido novoStatus, string? motivo)
    {
        if (Status == novoStatus)
            throw new InvalidOperationException("O pedido já está nesse status.");

        if (Status == StatusPedido.Cancelado)
            throw new InvalidOperationException("Um pedido cancelado não pode ter seu status alterado.");

        if (Status == StatusPedido.Enviado)
            throw new InvalidOperationException("Um pedido enviado não pode ter seu status alterado.");

        if (!TransicaoValida(Status, novoStatus))
            throw new InvalidOperationException($"Transição de status inválida: {Status} para {novoStatus}.");

        var statusAnterior = Status;

        Status = novoStatus;
        DefinirDataAtualizacao();

        AdicionarHistoricoStatus(statusAnterior, novoStatus, motivo);
    }

    private static bool TransicaoValida(StatusPedido statusAtual, StatusPedido novoStatus)
    {
        return statusAtual switch
        {
            StatusPedido.Criado => novoStatus is StatusPedido.Pago or StatusPedido.Cancelado,
            StatusPedido.Pago => novoStatus is StatusPedido.Enviado,
            _ => false
        };
    }

    private void AdicionarHistoricoStatus(
        StatusPedido? statusAnterior,
        StatusPedido novoStatus,
        string? motivo)
    {
        var historico = new HistoricoStatusPedido(
            Id,
            statusAnterior,
            novoStatus,
            motivo);

        _historicoStatus.Add(historico);
    }

    public bool DeveRetornarEstoqueAoCancelar()
    {
        return Status == StatusPedido.Cancelado;
    }
}