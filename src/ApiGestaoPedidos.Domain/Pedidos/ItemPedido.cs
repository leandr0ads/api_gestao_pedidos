using ApiGestaoPedidos.Domain.Comum;

namespace ApiGestaoPedidos.Domain.Pedidos;

public class ItemPedido : Entidade
{
    public Guid PedidoId { get; private set; }
    public Guid ProdutoId { get; private set; }
    public int Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public decimal ValorTotal { get; private set; }

    private ItemPedido()
    {
    }

    public ItemPedido(Guid produtoId, int quantidade, decimal precoUnitario)
    {
        if (produtoId == Guid.Empty)
            throw new ArgumentException("O produto é obrigatório.", nameof(produtoId));

        if (quantidade <= 0)
            throw new ArgumentException("A quantidade do item deve ser maior que zero.", nameof(quantidade));

        if (precoUnitario <= 0)
            throw new ArgumentException("O preço unitário deve ser maior que zero.", nameof(precoUnitario));

        ProdutoId = produtoId;
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
        ValorTotal = quantidade * precoUnitario;
    }

    internal void DefinirPedidoId(Guid pedidoId)
    {
        if (pedidoId == Guid.Empty)
            throw new ArgumentException("O pedido é obrigatório.", nameof(pedidoId));

        PedidoId = pedidoId;
    }
}