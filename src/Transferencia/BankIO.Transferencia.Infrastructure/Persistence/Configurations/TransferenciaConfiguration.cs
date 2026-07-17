using BankIO.Transferencia.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankIO.Transferencia.Infrastructure.Persistence.Configurations;

public class TransferenciaConfiguration : IEntityTypeConfiguration<TransferenciaEntity>
{
    public void Configure(EntityTypeBuilder<TransferenciaEntity> builder)
    {
        builder.ToTable("TRANSFERENCIA");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("IDTRANSFERENCIA");
        builder.Property(x => x.IdContaCorrenteOrigem).HasColumnName("IDCONTACORRENTE_ORIGEM").IsRequired();
        builder.Property(x => x.IdContaCorrenteDestino).HasColumnName("IDCONTACORRENTE_DESTINO").IsRequired();
        builder.Property(x => x.DataMovimento).HasColumnName("DATAMOVIMENTO").IsRequired();
        builder.Property(x => x.Valor).HasColumnName("VALOR").HasPrecision(18, 2).IsRequired();

        builder.HasIndex(x => x.IdContaCorrenteOrigem);
        builder.HasIndex(x => x.IdContaCorrenteDestino);
    }
}
