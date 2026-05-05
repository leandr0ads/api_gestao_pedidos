using ApiGestaoPedidos.Domain.Pedidos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiGestaoPedidos.Infrastructure.Dados.Mapeamentos;

public class PedidoMapeamento : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");

        builder.HasKey(pedido => pedido.Id);

        builder.Property(pedido => pedido.ClienteId)
            .IsRequired();

        builder.Property(pedido => pedido.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(pedido => pedido.ValorTotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(pedido => pedido.DataCriacaoUtc)
            .IsRequired();

        builder.Property(pedido => pedido.DataAtualizacaoUtc);

        builder.HasMany(pedido => pedido.Itens)
            .WithOne()
            .HasForeignKey(item => item.PedidoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(pedido => pedido.HistoricoStatus)
            .WithOne()
            .HasForeignKey(historico => historico.PedidoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(pedido => pedido.Itens)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(pedido => pedido.HistoricoStatus)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}