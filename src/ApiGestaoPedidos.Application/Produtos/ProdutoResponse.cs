namespace ApiGestaoPedidos.Application.Produtos;

public sealed record ProdutoResponse(
    Guid Id,
    string Nome,
    string? Descricao,
    decimal Preco,
    int QuantidadeEstoque,
    bool Ativo,
    DateTime DataCriacaoUtc,
    DateTime? DataAtualizacaoUtc);