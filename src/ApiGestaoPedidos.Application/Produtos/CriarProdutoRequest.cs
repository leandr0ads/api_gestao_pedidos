namespace ApiGestaoPedidos.Application.Produtos;

public sealed record CriarProdutoRequest(
    string Nome,
    string? Descricao,
    decimal Preco,
    int QuantidadeEstoque);