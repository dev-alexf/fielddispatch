using FieldDispatch.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldDispatch.Infrastructure.Data.Configurations;

public class OrdemServicoConfiguration : IEntityTypeConfiguration<OrdemServico>
{
    public void Configure(EntityTypeBuilder<OrdemServico> builder)
    {
        builder.Property(o => o.Numero).IsRequired().HasMaxLength(20);
        builder.HasIndex(o => o.Numero).IsUnique();

        builder.Property(o => o.Descricao).IsRequired().HasMaxLength(2000);
        builder.Property(o => o.ObservacoesFechamento).HasMaxLength(2000);

        builder.Property(o => o.Tipo).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.Prioridade).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);

        builder.Ignore(o => o.TempoResposta);
        builder.Ignore(o => o.TempoExecucao);

        builder.HasOne(o => o.Cliente)
            .WithMany(c => c.OrdensServico)
            .HasForeignKey(o => o.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Tecnico)
            .WithMany(t => t.OrdensServico)
            .HasForeignKey(o => o.TecnicoId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(o => o.Status);
    }
}
