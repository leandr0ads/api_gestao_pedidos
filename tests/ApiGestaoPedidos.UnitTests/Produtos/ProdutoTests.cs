using ApiGestaoPedidos.Domain.Produtos;
using FluentAssertions;

namespace ApiGestaoPedidos.UnitTests.Produtos;

public class ProdutoTests
{
    [Fact]
    public void CriarProduto_DeveFalhar_QuandoPrecoForZeroOuNegativo()
    {
        Action act = () => new Produto("Produto Teste", "Descrição", 0, 10);

        act.Should()
            .Throw<ArgumentException>()
            .WithMessage("O preço do produto deve ser maior que zero.*");
    }

    [Fact]
    public void CriarProduto_DeveFalhar_QuandoEstoqueForNegativo()
    {
        Action act = () => new Produto("Produto Teste", "Descrição", 10, -1);

        act.Should()
            .Throw<ArgumentException>()
            .WithMessage("O estoque não pode ser negativo.*");
    }

    [Fact]
    public void DebitarEstoque_DeveReduzirQuantidade_QuandoHouverEstoque()
    {
        var produto = new Produto("Produto Teste", "Descrição", 10, 5);

        produto.DebitarEstoque(2);

        produto.QuantidadeEstoque.Should().Be(3);
    }

    [Fact]
    public void DebitarEstoque_DeveFalhar_QuandoNaoHouverEstoqueSuficiente()
    {
        var produto = new Produto("Produto Teste", "Descrição", 10, 1);

        Action act = () => produto.DebitarEstoque(2);

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("Estoque insuficiente para o produto.");
    }

    [Fact]
    public void DebitarEstoque_DeveFalhar_QuandoProdutoEstiverInativo()
    {
        var produto = new Produto("Produto Teste", "Descrição", 10, 5);
        produto.Desativar();

        Action act = () => produto.DebitarEstoque(1);

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("Produtos inativos não podem sofrer movimentação de estoque em novos pedidos.");
    }

    [Fact]
    public void RetornarEstoque_DeveAumentarQuantidade()
    {
        var produto = new Produto("Produto Teste", "Descrição", 10, 5);

        produto.RetornarEstoque(3);

        produto.QuantidadeEstoque.Should().Be(8);
    }
}