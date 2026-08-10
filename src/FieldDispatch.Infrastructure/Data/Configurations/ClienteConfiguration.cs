using FieldDispatch.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldDispatch.Infrastructure.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.Property(c => c.Nome).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Documento).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Telefone).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Email).HasMaxLength(200);
        builder.Property(c => c.Observacoes).HasMaxLength(2000);

        builder.OwnsOne(c => c.Endereco, endereco =>
        {
            endereco.Property(e => e.Logradouro).IsRequired().HasMaxLength(200).HasColumnName("Logradouro");
            endereco.Property(e => e.Numero).IsRequired().HasMaxLength(20).HasColumnName("Numero");
            endereco.Property(e => e.Complemento).HasMaxLength(100).HasColumnName("Complemento");
            endereco.Property(e => e.Bairro).IsRequired().HasMaxLength(100).HasColumnName("Bairro");
            endereco.Property(e => e.Cidade).IsRequired().HasMaxLength(100).HasColumnName("Cidade");
            endereco.Property(e => e.Uf).IsRequired().HasMaxLength(2).HasColumnName("Uf");
            endereco.Property(e => e.Cep).IsRequired().HasMaxLength(9).HasColumnName("Cep");
        });

        builder.Navigation(c => c.Endereco).IsRequired();

        builder.HasIndex(c => c.Documento).IsUnique();
    }
}
