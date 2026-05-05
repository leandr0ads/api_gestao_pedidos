using ApiGestaoPedidos.Domain.Pedidos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiGestaoPedidos.Infrastructure.Dados.Mapeamentos;

public class HistoricoStatusPedidoMapeamento : IEntityTypeConfiguration<HistoricoStatusPedido>
{
    public void Configure(EntityTypeBuilder<HistoricoStatusPedido> builder)
    {
        builder.ToTable("HistoricosStatusPedido");

        builder.HasKey(historico => historico.Id);

        builder.Property(historico => historico.PedidoId)
            .IsRequired();

        builder.Property(historico => historico.StatusAnterior)
            .HasConversion<int?>();

        builder.Property(historico => historico.NovoStatus)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(historico => historico.DataAlteracaoUtc)
            .IsRequired();

        builder.Property(historico => historico.Motivo)
            .HasMaxLength(500);

        builder.Property(historico => historico.DataCriacaoUtc)
            .IsRequired();

        builder.Property(historico => historico.DataAtualizacaoUtc);
    }
}