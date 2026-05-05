using ApiGestaoPedidos.Domain.Produtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiGestaoPedidos.Infrastructure.Dados.Mapeamentos;

public class ProdutoMapeamento : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produtos");

        builder.HasKey(produto => produto.Id);

        builder.Property(produto => produto.Nome)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(produto => produto.Descricao)
            .HasMaxLength(1000);

        builder.Property(produto => produto.Preco)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(produto => produto.QuantidadeEstoque)
            .IsRequired();

        builder.Property(produto => produto.Ativo)
            .IsRequired();

        builder.Property(produto => produto.DataCriacaoUtc)
            .IsRequired();

        builder.Property(produto => produto.DataAtualizacaoUtc);
    }
}