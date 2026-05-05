using ApiGestaoPedidos.Domain.Pedidos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiGestaoPedidos.Infrastructure.Dados.Mapeamentos;

public class ItemPedidoMapeamento : IEntityTypeConfiguration<ItemPedido>
{
    public void Configure(EntityTypeBuilder<ItemPedido> builder)
    {
        builder.ToTable("ItensPedido");

        builder.HasKey(item => item.Id);

        builder.Property(item => item.PedidoId)
            .IsRequired();

        builder.Property(item => item.ProdutoId)
            .IsRequired();

        builder.Property(item => item.Quantidade)
            .IsRequired();

        builder.Property(item => item.PrecoUnitario)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(item => item.ValorTotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(item => item.DataCriacaoUtc)
            .IsRequired();

        builder.Property(item => item.DataAtualizacaoUtc);
    }
}