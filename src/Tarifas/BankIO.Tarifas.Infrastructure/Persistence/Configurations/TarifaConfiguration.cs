using BankIO.Tarifas.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankIO.Tarifas.Infrastructure.Persistence.Configurations;

public class TarifaConfiguration : IEntityTypeConfiguration<TarifaEntity>
{
    public void Configure(EntityTypeBuilder<TarifaEntity> builder)
    {
        builder.ToTable("TARIFA");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("IDTARIFA");
        builder.Property(x => x.IdContaCorrente).HasColumnName("IDCONTACORRENTE").IsRequired();
        builder.Property(x => x.DataMovimento).HasColumnName("DATAMOVIMENTO").IsRequired();
        builder.Property(x => x.Valor).HasColumnName("VALOR").HasPrecision(18, 2).IsRequired();

        builder.HasIndex(x => x.IdContaCorrente);
    }
}
