namespace ApiGestaoPedidos.Application.Produtos;

public sealed record AtualizarProdutoRequest(
    string Nome,
    string? Descricao);