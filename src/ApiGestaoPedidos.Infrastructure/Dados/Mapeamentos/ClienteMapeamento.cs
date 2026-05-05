using ApiGestaoPedidos.Domain.Clientes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiGestaoPedidos.Infrastructure.Dados.Mapeamentos;

public class ClienteMapeamento : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.HasKey(cliente => cliente.Id);

        builder.Property(cliente => cliente.Nome)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(cliente => cliente.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(cliente => cliente.Documento)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(cliente => cliente.Ativo)
            .IsRequired();

        builder.Property(cliente => cliente.DataCriacaoUtc)
            .IsRequired();

        builder.Property(cliente => cliente.DataAtualizacaoUtc);

        builder.HasIndex(cliente => cliente.Email);
        builder.HasIndex(cliente => cliente.Documento);
    }
}