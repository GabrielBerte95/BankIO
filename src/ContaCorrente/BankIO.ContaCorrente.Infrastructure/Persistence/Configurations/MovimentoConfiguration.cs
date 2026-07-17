using BankIO.ContaCorrente.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankIO.ContaCorrente.Infrastructure.Persistence.Configurations;

public class MovimentoConfiguration : IEntityTypeConfiguration<MovimentoEntity>
{
    public void Configure(EntityTypeBuilder<MovimentoEntity> builder)
    {
        builder.ToTable("MOVIMENTO", t => t.HasCheckConstraint("CK_MOVIMENTO_TIPO", "TIPOMOVIMENTO IN ('C', 'D')"));

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("IDMOVIMENTO");
        builder.Property(x => x.IdContaCorrente).HasColumnName("IDCONTACORRENTE").IsRequired();
        builder.Property(x => x.DataMovimento).HasColumnName("DATAMOVIMENTO").IsRequired();
        builder.Property(x => x.TipoMovimento).HasColumnName("TIPOMOVIMENTO").HasColumnType("char(1)").IsRequired();
        builder.Property(x => x.Valor).HasColumnName("VALOR").HasPrecision(18, 2).IsRequired();

        builder.HasIndex(x => x.IdContaCorrente);
    }
}
