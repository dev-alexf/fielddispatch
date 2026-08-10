using FieldDispatch.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldDispatch.Infrastructure.Data.Configurations;

public class TecnicoConfiguration : IEntityTypeConfiguration<Tecnico>
{
    public void Configure(EntityTypeBuilder<Tecnico> builder)
    {
        builder.Property(t => t.Nome).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Documento).IsRequired().HasMaxLength(20);
        builder.Property(t => t.Telefone).IsRequired().HasMaxLength(20);
        builder.Property(t => t.Email).HasMaxLength(200);

        builder.HasIndex(t => t.Documento).IsUnique();
    }
}
