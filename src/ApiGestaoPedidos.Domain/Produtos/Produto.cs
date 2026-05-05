using ApiGestaoPedidos.Domain.Comum;

namespace ApiGestaoPedidos.Domain.Produtos;

public class Produto : Entidade
{
    public string Nome { get; private set; }
    public string? Descricao { get; private set; }
    public decimal Preco { get; private set; }
    public int QuantidadeEstoque { get; private set; }
    public bool Ativo { get; private set; }

    private Produto()
    {
    }

    public Produto(string nome, string? descricao, decimal preco, int quantidadeEstoque)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do produto é obrigatório.", nameof(nome));

        if (preco <= 0)
            throw new ArgumentException("O preço do produto deve ser maior que zero.", nameof(preco));

        if (quantidadeEstoque < 0)
            throw new ArgumentException("O estoque não pode ser negativo.", nameof(quantidadeEstoque));

        Nome = nome.Trim();
        Descricao = descricao?.Trim();
        Preco = preco;
        QuantidadeEstoque = quantidadeEstoque;
        Ativo = true;
    }

    public void Atualizar(string nome, string? descricao)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do produto é obrigatório.", nameof(nome));

        Nome = nome.Trim();
        Descricao = descricao?.Trim();

        DefinirDataAtualizacao();
    }

    public void AtualizarPreco(decimal preco)
    {
        if (preco <= 0)
            throw new ArgumentException("O preço do produto deve ser maior que zero.", nameof(preco));

        Preco = preco;
        DefinirDataAtualizacao();
    }

    public void AtualizarEstoque(int quantidadeEstoque)
    {
        if (quantidadeEstoque < 0)
            throw new ArgumentException("O estoque não pode ser negativo.", nameof(quantidadeEstoque));

        QuantidadeEstoque = quantidadeEstoque;
        DefinirDataAtualizacao();
    }

    public void DebitarEstoque(int quantidade)
    {
        if (!Ativo)
            throw new InvalidOperationException("Produtos inativos não podem sofrer movimentação de estoque em novos pedidos.");

        if (quantidade <= 0)
            throw new ArgumentException("A quantidade deve ser maior que zero.", nameof(quantidade));

        if (QuantidadeEstoque < quantidade)
            throw new InvalidOperationException("Estoque insuficiente para o produto.");

        QuantidadeEstoque -= quantidade;
        DefinirDataAtualizacao();
    }

    public void RetornarEstoque(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("A quantidade deve ser maior que zero.", nameof(quantidade));

        QuantidadeEstoque += quantidade;
        DefinirDataAtualizacao();
    }

    public void Desativar()
    {
        if (!Ativo)
            return;

        Ativo = false;
        DefinirDataAtualizacao();
    }

    public void Ativar()
    {
        if (Ativo)
            return;

        Ativo = true;
        DefinirDataAtualizacao();
    }

    public void GarantirQuePodeSerAdicionadoAoPedido()
    {
        if (!Ativo)
            throw new InvalidOperationException("Produtos inativos não podem ser adicionados a novos pedidos.");

        if (QuantidadeEstoque <= 0)
            throw new InvalidOperationException("Produto sem estoque disponível.");
    }
}