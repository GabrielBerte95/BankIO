using BankIO.ContaCorrente.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankIO.ContaCorrente.Infrastructure.Persistence.Configurations;

public class ContaCorrenteConfiguration : IEntityTypeConfiguration<ContaCorrenteEntity>
{
    public void Configure(EntityTypeBuilder<ContaCorrenteEntity> builder)
    {
        builder.ToTable("CONTACORRENTE", t => t.HasCheckConstraint("CK_CONTACORRENTE_ATIVO", "ATIVO IN (0, 1)"));

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("IDCONTACORRENTE");
        builder.Property(x => x.Numero).HasColumnName("NUMERO").IsRequired();
        builder.HasIndex(x => x.Numero).IsUnique();
        builder.Property(x => x.Nome).HasColumnName("NOME").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Ativo).HasColumnName("ATIVO").HasDefaultValue(false).IsRequired();
        builder.Property(x => x.Senha).HasColumnName("SENHA").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Salt).HasColumnName("SALT").HasMaxLength(100).IsRequired();

        builder.HasMany(x => x.Movimentos)
            .WithOne(x => x.ContaCorrente)
            .HasForeignKey(x => x.IdContaCorrente)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
